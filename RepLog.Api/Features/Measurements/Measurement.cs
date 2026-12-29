namespace RepLog.Api.Features.Measurements;

// One value per metric per day
public class Measurement
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public string Metric { get; set; } = "";
    public DateOnly Date { get; set; }

    // Kilograms for body weight, centimeters for everything else
    public double Value { get; set; }
}

public static class Metrics
{
    public const string Weight = "weight";
    public const string Arm = "arm";
    public const string Thigh = "thigh";
    public const string Forearm = "forearm";
    public const string Chest = "chest";
    public const string Waist = "waist";
    public const string Calf = "calf";
}
