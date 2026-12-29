namespace RepLog.Api.Features.Supplements;

public class Supplement
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";

    // Removed supplements are kept, so past checklists still show them
    public DateOnly? RemovedOn { get; set; }

    // Every edit adds a version, so past checklists don't change. Oldest first.
    public List<SupplementSchedule> Schedule { get; set; } = [];

    // The version that applies on a date, or null if there is none
    public SupplementSchedule? ScheduleOn(DateOnly date) =>
        RemovedOn <= date ? null : Schedule.LastOrDefault(s => s.From <= date);

    public bool IsPlannedOn(DateOnly date)
    {
        SupplementSchedule? schedule = ScheduleOn(date);
        if (schedule is null)
        {
            return false;
        }

        return schedule.Days == 0
            ? schedule.From == date
            : (schedule.Days & (1 << ClientClock.DayIndex(date))) != 0;
    }
}

// Stored as JSON on the supplement
public class SupplementSchedule
{
    public DateOnly From { get; set; }
    public string Name { get; set; } = "";
    public string Amount { get; set; } = "";
    public string Time { get; set; } = IntakeTimes.Anytime;

    // One bit per weekday, Monday = 1 ... Sunday = 64. 0 means only on the From date.
    public int Days { get; set; }
}

// A supplement that was taken. Keeps its own copy of the details, so later edits don't change history.
public class SupplementIntake
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public int SupplementId { get; set; }
    public DateOnly Date { get; set; }
    public string Name { get; set; } = "";
    public string Amount { get; set; } = "";
    public string Time { get; set; } = IntakeTimes.Anytime;
}

public static class IntakeTimes
{
    public const string Anytime = "Anytime";
    public const string Morning = "Morning";
    public const string Afternoon = "Afternoon";
    public const string Evening = "Evening";
}
