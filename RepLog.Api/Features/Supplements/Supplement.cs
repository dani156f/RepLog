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

    public SupplementSchedule? PlannedOn(DateOnly date, SupplementWeek? week)
    {
        if (RemovedOn <= date)
        {
            return null;
        }

        int weekday = 1 << ClientClock.DayIndex(date);

        if (week?.Items.SingleOrDefault(i => i.SupplementId == Id) is SupplementWeekItem item)
        {
            return (item.Days & weekday) == 0
                ? null
                : new SupplementSchedule { From = date, Name = item.Name, Amount = item.Amount, Time = item.Time, Days = item.Days };
        }

        SupplementSchedule? schedule = ScheduleOn(date);
        bool planned = schedule is { Days: 0 } ? schedule.From == date : (schedule?.Days & weekday) > 0;
        return planned ? schedule : null;
    }

    public SupplementWeekItem? WeekItem(DateOnly start, SupplementWeek? week)
    {
        if (week?.Items.SingleOrDefault(i => i.SupplementId == Id) is SupplementWeekItem item)
        {
            return item.Copy();
        }

        SupplementSchedule? schedule = ScheduleOn(start.AddDays(6));
        int days = schedule?.Days ?? 0;

        if (schedule is { Days: 0 })
        {
            if (schedule.From < start)
            {
                return null;
            }

            days = 1 << ClientClock.DayIndex(schedule.From);
        }

        schedule ??= Schedule[^1];
        return new SupplementWeekItem { SupplementId = Id, Name = schedule.Name, Amount = schedule.Amount, Time = schedule.Time, Days = days };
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
