namespace RepLog.Api.Features.Training;

// A week is only stored once it has been planned or checked off.
// Other weeks follow the latest week before them that repeats.
public class TrainingWeek
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";

    // Always a Monday
    public DateOnly Start { get; set; }

    public string Repeat { get; set; } = WeekRepeat.Inherit;
    public List<Workout> Days { get; set; } = [];
}

// Stored as JSON on the week
public class Workout
{
    // Monday = 0 ... Sunday = 6
    public int Day { get; set; }
    public string Name { get; set; } = "";
    public string Notes { get; set; } = "";
    public bool Done { get; set; }

    public Workout CopyAsNew() => new() { Day = Day, Name = Name, Notes = Notes };
}

public static class WeekRepeat
{
    // Checked off, but the plan itself comes from an earlier week
    public const string Inherit = "inherit";

    // This plan is used for all following weeks
    public const string Repeat = "repeat";

    // Only this week, and earlier plans stop repeating
    public const string Stop = "stop";

    public const string Once = "once";
}
