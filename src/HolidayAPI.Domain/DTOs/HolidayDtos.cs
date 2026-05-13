namespace HolidayAPI.Domain.DTOs;

public class HolidayApiDto
{
    public string Date { get; set; } = string.Empty;
    public string LocalName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string CountryCode { get; set; } = string.Empty;
    public bool Fixed { get; set; }
    public bool Global { get; set; }
    public string[]? Counties { get; set; }
    public int? LaunchYear { get; set; }
    public string[]? Types { get; set; }
}

public class HolidayResponseDto
{
    public DateTime Date { get; set; }
    public string LocalName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string CountryCode { get; set; } = string.Empty;
}

public class HolidayCountDto
{
    public string CountryCode { get; set; } = string.Empty;
    public int PublicHolidaysNotOnWeekend { get; set; }
}

public class CommonHolidayDto
{
    public DateTime Date { get; set; }
    public string FirstCountryLocalName { get; set; } = string.Empty;
    public string FirstCountryName { get; set; } = string.Empty;
    public string SecondCountryLocalName { get; set; } = string.Empty;
    public string SecondCountryName { get; set; } = string.Empty;
}
