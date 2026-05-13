using HolidayAPI.Domain.DTOs;

namespace HolidayAPI.Application.Services;
public interface INagerApiClient
{
    Task<List<HolidayApiDto>> GetHolidaysAsync(string countryCode, int year, CancellationToken cancellationToken = default);
}

public class NagerApiClient : INagerApiClient
{
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "https://date.nager.at/api/v3";

    public NagerApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    public async Task<List<HolidayApiDto>> GetHolidaysAsync(string countryCode, int year, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(countryCode))
            throw new ArgumentException("Country code cannot be null or empty.", nameof(countryCode));

        if (year < 1900 || year > 2100)
            throw new ArgumentException("Year must be between 1900 and 2100.", nameof(year));

        try
        {
            var url = $"{BaseUrl}/PublicHolidays/{year}/{countryCode.ToUpper()}";
            var response = await _httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var holidays = System.Text.Json.JsonSerializer.Deserialize<List<HolidayApiDto>>(
                json,
                new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            ) ?? new List<HolidayApiDto>();

            return holidays;
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException($"Failed to retrieve holidays from Nager.at API for country '{countryCode}' and year '{year}'.", ex);
        }
    }
}
