namespace RepLog.Api.Features;

// "Today" depends on where the user is, so the client sends its UTC offset with every request
public static class ClientClock
{
    public const string OffsetHeader = "X-Timezone-Offset";

    // The offset is in minutes, as returned by JavaScript's Date.getTimezoneOffset() (UTC+2 is -120)
    public static DateOnly Today(HttpRequest request)
    {
        bool valid = int.TryParse(request.Headers[OffsetHeader], out int offset) && offset is >= -840 and <= 720;
        return DateOnly.FromDateTime(DateTime.UtcNow.AddMinutes(valid ? -offset : 0));
    }

    public static DateOnly Monday(DateOnly date) => date.AddDays(-DayIndex(date));

    // Monday = 0 ... Sunday = 6
    public static int DayIndex(DateOnly date) => ((int)date.DayOfWeek + 6) % 7;
}
