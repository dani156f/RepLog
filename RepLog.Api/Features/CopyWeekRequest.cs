using System.ComponentModel.DataAnnotations;

namespace RepLog.Api.Features;

public record CopyWeekRequest(DateOnly From, DateOnly To, [Range(1, 52)] int Weeks)
{
    public string? Check(DateOnly today)
    {
        if (ClientClock.Monday(From) != From || ClientClock.Monday(To) != To)
        {
            return "A week must start on a Monday.";
        }

        if (To < ClientClock.Monday(today))
        {
            return "Past plans are locked to preserve history.";
        }

        return To > today.AddYears(5) ? "That week is too far ahead." : null;
    }

    public IEnumerable<DateOnly> Targets() => Enumerable.Range(0, Weeks).Select(i => To.AddDays(7 * i));
}
