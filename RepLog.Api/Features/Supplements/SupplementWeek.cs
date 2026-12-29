namespace RepLog.Api.Features.Supplements;

public class SupplementWeek
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";

    public DateOnly Start { get; set; }

    public DateOnly From { get; set; }

    public List<SupplementWeekItem> Items { get; set; } = [];
}

public class SupplementWeekItem
{
    public int SupplementId { get; set; }
    public string Name { get; set; } = "";
    public string Amount { get; set; } = "";
    public string Time { get; set; } = IntakeTimes.Anytime;

    public int Days { get; set; }

    public SupplementWeekItem Copy() => (SupplementWeekItem)MemberwiseClone();
}
