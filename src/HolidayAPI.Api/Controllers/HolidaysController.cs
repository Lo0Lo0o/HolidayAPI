using HolidayAPI.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace HolidayAPI.Api.Controllers;


[ApiController]
[Route("api/[controller]")]
public class HolidaysController : ControllerBase
{
    private readonly IHolidayService _holidayService;
    private readonly ILogger<HolidaysController> _logger;

    public HolidaysController(IHolidayService holidayService, ILogger<HolidaysController> logger)
    {
        _holidayService = holidayService ?? throw new ArgumentNullException(nameof(holidayService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    [HttpPost("sync")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SyncHolidays(
        [FromQuery] string countryCodes,
        [FromQuery] int year = -1,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (year == -1)
                year = DateTime.UtcNow.Year;

            if (string.IsNullOrWhiteSpace(countryCodes))
                return BadRequest(new { message = "Country codes must be provided as comma-separated values." });

            var codes = countryCodes.Split(',').Select(c => c.Trim().ToUpper()).ToList();

            _logger.LogInformation("Starting sync for countries {Countries} and year {Year}", string.Join(", ", codes), year);
            
            await _holidayService.SyncHolidaysAsync(codes, year, cancellationToken);

            _logger.LogInformation("Successfully synced holidays for {Count} countries", codes.Count);
            
            return Ok(new { message = "Holidays synchronized successfully.", countriesSynced = codes.Count, year });
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning("Validation error during sync: {Message}", ex.Message);
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during holiday sync");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred during synchronization." });
        }
    }

    [HttpGet("last-three/{countryCode}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetLastThreeCelebratedHolidays([FromRoute] string countryCode, CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(countryCode) || countryCode.Length != 2)
                return BadRequest(new { message = "Country code must be a valid 2-letter ISO code." });

            _logger.LogInformation("Fetching last 3 holidays for country {CountryCode}", countryCode);
            
            var holidays = await _holidayService.GetLastThreeCelebratedHolidaysAsync(countryCode.ToUpper(), cancellationToken);
             
            if (!holidays.Any())
                return NotFound(new { message = $"No holidays found for country {countryCode}." });

            holidays = holidays.OrderByDescending(o => o.Date).ToList();
            return Ok(holidays);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching last three holidays for {CountryCode}", countryCode);
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while fetching holidays." });
        }
    }

    [HttpGet("weekday-count")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetPublicHolidaysNotOnWeekends([FromQuery] int year, [FromQuery] string countryCodes, CancellationToken cancellationToken = default)
    {
        try
        {
            if (year < 1900 || year > 2100)
                return BadRequest(new { message = "Year must be between 1900 and 2100." });

            if (string.IsNullOrWhiteSpace(countryCodes))
                return BadRequest(new { message = "Country codes must be provided as comma-separated values." });

            var codes = countryCodes.Split(',').Select(c => c.Trim().ToUpper()).ToList();

            _logger.LogInformation("Fetching weekday holiday counts for year {Year} and countries {Countries}", year, string.Join(", ", codes));
            
            var results = await _holidayService.GetPublicHolidaysNotOnWeekendsAsync(year, codes, cancellationToken);

            if (!results.Any())
                return Ok(new { message = "No public holidays found for the specified criteria.", data = results });

            return Ok(results);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching weekday holiday counts");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while fetching holiday counts." });
        }
    }

    [HttpGet("common/{countryCode1}/{countryCode2}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCommonHolidays([FromQuery] int year, [FromRoute] string countryCode1, [FromRoute] string countryCode2, CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(countryCode1) || countryCode1.Length != 2)
                return BadRequest(new { message = "First country code must be a valid 2-letter ISO code." });

            if (string.IsNullOrWhiteSpace(countryCode2) || countryCode2.Length != 2)
                return BadRequest(new { message = "Second country code must be a valid 2-letter ISO code." });

            _logger.LogInformation("Fetching common holidays between {CountryCode1} and {CountryCode2}", countryCode1, countryCode2);
            
            var commonHolidays = await _holidayService.GetCommonHolidaysAsync(
                year,
                countryCode1.ToUpper(),
                countryCode2.ToUpper(),
                cancellationToken);

            if (!commonHolidays.Any())
                return NotFound(new { message = $"No common holidays found between {countryCode1} and {countryCode2}." });

            return Ok(commonHolidays);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching common holidays between {CountryCode1} and {CountryCode2}", countryCode1, countryCode2);
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while fetching common holidays." });
        }
    }

    [HttpGet("health")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Health()
    {
        return Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
    }
}
