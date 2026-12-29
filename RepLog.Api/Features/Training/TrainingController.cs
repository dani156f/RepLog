using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepLog.Api.Data;

namespace RepLog.Api.Features.Training;

[ApiController]
[Route("api/training/weeks")]
public class TrainingController(AppDbContext db, UserManager<AppUser> userManager) : ControllerBase
{
    public record WorkoutRequest(
        [Range(0, 6)] int Day,
        [Required, MaxLength(80)] string Name,
        [MaxLength(1500)] string? Notes);

    public record WeekRequest(bool Repeat, [Required, MaxLength(7)] List<WorkoutRequest> Days);

    public record CheckRequest(bool Done);

    public record WorkoutResponse(int Day, string Name, string Notes, bool Done);

    public record WeekResponse(DateOnly Start, string Repeat, List<WorkoutResponse> Days);

    private string UserId => userManager.GetUserId(User)!;

    private IQueryable<TrainingWeek> MyWeeks => db.TrainingWeeks.Where(w => w.UserId == UserId);

    private static WeekResponse ToResponse(TrainingWeek week) =>
        new(week.Start, week.Repeat, week.Days
            .OrderBy(d => d.Day)
            .Select(d => new WorkoutResponse(d.Day, d.Name, d.Notes, d.Done))
            .ToList());

    // GET /api/training/weeks - only stored weeks, the client works out the repeating ones
    [HttpGet]
    public async Task<List<WeekResponse>> List()
    {
        List<TrainingWeek> weeks = await MyWeeks.AsNoTracking().OrderBy(w => w.Start).ToListAsync();
        return weeks.Select(ToResponse).ToList();
    }

    // PUT /api/training/weeks/2026-01-05 - saves the plan for a week
    [HttpPut("{start}")]
    public async Task<ActionResult<WeekResponse>> Save(DateOnly start, WeekRequest request)
    {
        if (ClientClock.Monday(start) != start)
        {
            return Invalid("A week must start on a Monday.");
        }

        if (start < ClientClock.Monday(ClientClock.Today(Request)))
        {
            return Invalid("Past plans are locked to preserve history.");
        }

        if (request.Days.DistinctBy(d => d.Day).Count() != request.Days.Count)
        {
            return Invalid("Each day can only have one workout.");
        }

        TrainingWeek week = await FindOrCreate(start);
        List<Workout> previous = week.Days;

        week.Repeat = request.Repeat ? WeekRepeat.Repeat
            : week.Repeat == WeekRepeat.Once ? WeekRepeat.Once
            : WeekRepeat.Stop;
        week.Days = request.Days
            .Select(d => new Workout
            {
                Day = d.Day,
                Name = d.Name.Trim(),
                Notes = d.Notes?.Trim() ?? "",
                // A workout stays checked off unless it was swapped for another one
                Done = previous.Any(old => old.Day == d.Day && old.Name == d.Name.Trim() && old.Done),
            })
            .ToList();

        await db.SaveChangesAsync();

        return ToResponse(week);
    }

    // PATCH /api/training/weeks/2026-01-05/days/0 - marks a workout done or not done
    [HttpPatch("{start}/days/{day:int:range(0,6)}")]
    public async Task<ActionResult<WeekResponse>> Check(DateOnly start, int day, CheckRequest request)
    {
        if (ClientClock.Monday(start) != start)
        {
            return Invalid("A week must start on a Monday.");
        }

        DateOnly today = ClientClock.Today(Request);
        if (start > today || start.AddDays(day) > today)
        {
            return Invalid("You can only check off today or earlier.");
        }

        TrainingWeek week = await FindOrCreate(start);
        Workout? workout = week.Days.SingleOrDefault(d => d.Day == day);
        if (workout is null)
        {
            return Invalid("No workout is planned for that day.");
        }

        workout.Done = request.Done;
        await db.SaveChangesAsync();

        return ToResponse(week);
    }

    [HttpPost("copy")]
    public async Task<ActionResult<List<WeekResponse>>> Copy(CopyWeekRequest request)
    {
        if (request.Check(ClientClock.Today(Request)) is string error)
        {
            return Invalid(error);
        }

        List<TrainingWeek> weeks = await MyWeeks.ToListAsync();
        List<Workout> plan = PlanFor(weeks, request.From);
        if (plan.Count == 0)
        {
            return Invalid("There are no workouts to copy in that week.");
        }

        foreach (DateOnly start in request.Targets())
        {
            TrainingWeek? week = weeks.SingleOrDefault(w => w.Start == start);
            if (week is null)
            {
                week = new TrainingWeek { UserId = UserId, Start = start };
                Add(week);
            }

            if (week.Repeat == WeekRepeat.Repeat)
            {
                KeepRepeatingAfter(week);
            }

            if (week.Repeat != WeekRepeat.Stop)
            {
                week.Repeat = WeekRepeat.Once;
            }

            List<Workout> done = week.Days.Where(d => d.Done).ToList();
            week.Days = [.. done, .. plan.Where(d => done.All(other => other.Day != d.Day)).Select(d => d.CopyAsNew())];
        }

        await db.SaveChangesAsync();

        return weeks.OrderBy(w => w.Start).Select(ToResponse).ToList();

        void Add(TrainingWeek week)
        {
            weeks.Add(week);
            db.TrainingWeeks.Add(week);
        }

        void KeepRepeatingAfter(TrainingWeek week)
        {
            for (DateOnly next = week.Start.AddDays(7); ; next = next.AddDays(7))
            {
                TrainingWeek? stored = weeks.SingleOrDefault(w => w.Start == next);
                if (stored is null)
                {
                    Add(new TrainingWeek
                    {
                        UserId = UserId,
                        Start = next,
                        Repeat = WeekRepeat.Repeat,
                        Days = week.Days.Select(d => d.CopyAsNew()).ToList(),
                    });
                    return;
                }

                if (stored.Repeat is WeekRepeat.Repeat or WeekRepeat.Stop)
                {
                    return;
                }
            }
        }
    }

    private static List<Workout> PlanFor(List<TrainingWeek> weeks, DateOnly start)
    {
        TrainingWeek? stored = weeks.SingleOrDefault(w => w.Start == start);
        TrainingWeek? rule = weeks
            .Where(w => w.Start < start && w.Repeat is WeekRepeat.Repeat or WeekRepeat.Stop)
            .MaxBy(w => w.Start);

        List<Workout> days = stored?.Days ?? (rule?.Repeat == WeekRepeat.Repeat ? rule.Days : []);
        return days.Select(d => d.CopyAsNew()).ToList();
    }

    // The stored week, or a new one filled in from the plan that repeats into it
    private async Task<TrainingWeek> FindOrCreate(DateOnly start)
    {
        TrainingWeek? week = await MyWeeks.SingleOrDefaultAsync(w => w.Start == start);
        if (week is not null)
        {
            return week;
        }

        TrainingWeek? rule = await MyWeeks
            .AsNoTracking()
            .Where(w => w.Start < start && (w.Repeat == WeekRepeat.Repeat || w.Repeat == WeekRepeat.Stop))
            .OrderByDescending(w => w.Start)
            .FirstOrDefaultAsync();

        week = new TrainingWeek { UserId = UserId, Start = start };

        if (rule?.Repeat == WeekRepeat.Repeat)
        {
            week.Days = rule.Days.Select(d => d.CopyAsNew()).ToList();
        }

        db.TrainingWeeks.Add(week);
        return week;
    }

    private ObjectResult Invalid(string detail) => Problem(detail, statusCode: StatusCodes.Status400BadRequest);
}
