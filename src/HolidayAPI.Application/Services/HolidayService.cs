using HolidayAPI.Domain.DTOs;
using HolidayAPI.Domain.Entities;
using HolidayAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HolidayAPI.Application.Services;

public interface IHolidayService
{
    Task SyncHolidaysAsync(List<string> countryCodes, int year, CancellationToken cancellationToken = default);
    Task<List<HolidayResponseDto>> GetLastThreeCelebratedHolidaysAsync(string countryCode, CancellationToken cancellationToken = default);
    Task<List<HolidayCountDto>> GetPublicHolidaysNotOnWeekendsAsync(int year, List<string> countryCodes, CancellationToken cancellationToken = default);
    Task<List<CommonHolidayDto>> GetCommonHolidaysAsync(int year, string countryCode1, string countryCode2, CancellationToken cancellationToken = default);
}

public class HolidayService : IHolidayService
{
    private readonly HolidayDbContext _dbContext;
    private readonly INagerApiClient _apiClient;

    public HolidayService(HolidayDbContext dbContext, INagerApiClient apiClient)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
    }

    public async Task SyncHolidaysAsync(List<string> countryCodes, int year, CancellationToken cancellationToken = default)
    {
        if (countryCodes == null || countryCodes.Count == 0)
            throw new ArgumentException("Country codes list cannot be null or empty.", nameof(countryCodes));

        foreach (var countryCode in countryCodes)
        {
            var holidays = await _apiClient.GetHolidaysAsync(countryCode, year, cancellationToken);

            foreach (var apiHoliday in holidays)
            {
                if (!DateTime.TryParse(apiHoliday.Date, out var holidayDate))
                    continue;

                var existingHoliday = await _dbContext.Holidays
                    .FirstOrDefaultAsync(h => h.Date == holidayDate && h.CountryCode == countryCode, cancellationToken);

                var holiday = new Holiday
                {
                    Date = holidayDate,
                    LocalName = apiHoliday.LocalName ?? string.Empty,
                    Name = apiHoliday.Name ?? string.Empty,
                    CountryCode = countryCode,
                    Fixed = apiHoliday.Fixed,
                    Global = apiHoliday.Global,
                    Counties = apiHoliday.Counties != null ? string.Join(",", apiHoliday.Counties) : null,
                    LaunchYear = apiHoliday.LaunchYear,
                    Types = apiHoliday.Types != null ? string.Join(",", apiHoliday.Types) : string.Empty,
                    DayOfWeek = (int)holidayDate.DayOfWeek,
                    LastSyncedAt = DateTime.UtcNow
                };

                if (existingHoliday == null)
                {
                    _dbContext.Holidays.Add(holiday);
                }
                else
                {
                    existingHoliday.LocalName = holiday.LocalName;
                    existingHoliday.Name = holiday.Name;
                    existingHoliday.Fixed = holiday.Fixed;
                    existingHoliday.Global = holiday.Global;
                    existingHoliday.Counties = holiday.Counties;
                    existingHoliday.LaunchYear = holiday.LaunchYear;
                    existingHoliday.Types = holiday.Types;
                    existingHoliday.DayOfWeek = holiday.DayOfWeek;
                    existingHoliday.LastSyncedAt = holiday.LastSyncedAt;
                }
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<HolidayResponseDto>> GetLastThreeCelebratedHolidaysAsync(string countryCode, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(countryCode))
            throw new ArgumentException("Country code cannot be null or empty.", nameof(countryCode));

        var today = DateTime.Today.Date;
        var holidays = await _dbContext.Holidays
            .Where(h => h.CountryCode == countryCode && h.Types.Contains("Public") && h.Date <= today)
            .OrderByDescending(h => h.Date)
            .Take(3)
            .Select(h => new HolidayResponseDto
            {
                Date = h.Date,
                LocalName = h.LocalName,
                Name = h.Name,
                CountryCode = h.CountryCode
            })
            .ToListAsync(cancellationToken);

        return holidays.OrderBy(h => h.Date).ToList();
    }

    public async Task<List<HolidayCountDto>> GetPublicHolidaysNotOnWeekendsAsync(int year, List<string> countryCodes, CancellationToken cancellationToken = default)
    {
        if (countryCodes == null || countryCodes.Count == 0)
            throw new ArgumentException("Country codes list cannot be null or empty.", nameof(countryCodes));

        var result = await _dbContext.Holidays
            .Where(h => h.Types.Contains("Public") &&
                        h.Date.Year == year &&
                        countryCodes.Contains(h.CountryCode) &&
                        h.DayOfWeek != 0 && // 0 = Sunday
                        h.DayOfWeek != 6)   // 6 = Saturday
            .GroupBy(h => h.CountryCode)
            .Select(g => new HolidayCountDto
            {
                CountryCode = g.Key,
                PublicHolidaysNotOnWeekend = g.Count()
            })
            .OrderByDescending(h => h.PublicHolidaysNotOnWeekend)
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task<List<CommonHolidayDto>> GetCommonHolidaysAsync(int year, string countryCode1, string countryCode2, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(countryCode1))
            throw new ArgumentException("First country code cannot be null or empty.", nameof(countryCode1));

        if (string.IsNullOrWhiteSpace(countryCode2))
            throw new ArgumentException("Second country code cannot be null or empty.", nameof(countryCode2));

        var country1Holidays = await _dbContext.Holidays
            .Where(h => h.CountryCode == countryCode1 &&
                        h.Date.Year == year)
            .ToListAsync(cancellationToken);

        var country2Holidays = await _dbContext.Holidays
            .Where(h => h.CountryCode == countryCode2 &&
                        h.Date.Year == year)
            .ToListAsync(cancellationToken);

        var commonDates = country1Holidays
            .Select(h => h.Date.Date)
            .Intersect(country2Holidays.Select(h => h.Date.Date))
            .OrderBy(d => d)
            .ToList();

        var result = new List<CommonHolidayDto>();

        foreach (var date in commonDates)
        {
            var holiday1 = country1Holidays.FirstOrDefault(h => h.Date.Date == date);
            var holiday2 = country2Holidays.FirstOrDefault(h => h.Date.Date == date);

            if (holiday1 != null && holiday2 != null)
            {
                result.Add(new CommonHolidayDto
                {
                    Date = date,
                    FirstCountryLocalName = holiday1.LocalName,
                    FirstCountryName = holiday1.Name,
                    SecondCountryLocalName = holiday2.LocalName,
                    SecondCountryName = holiday2.Name
                });
            }
        }

        return result;
    }
}
