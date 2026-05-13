namespace HolidayAPI.Domain.Entities;

public class Holiday
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string LocalName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string CountryCode { get; set; } = string.Empty;
    public bool Fixed { get; set; }
    public bool Global { get; set; }
    public string? Counties { get; set; }
    public int? LaunchYear { get; set; }

    //list of holiday types "Public", "School", "Bank"
    public string Types { get; set; } = string.Empty;

    //0 = Sunday, 6 = Saturday
    public int DayOfWeek { get; set; }

    public DateTime LastSyncedAt { get; set; }
}
