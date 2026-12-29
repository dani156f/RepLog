using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepLog.Api.Data;

namespace RepLog.Api.Features.Supplements;

[ApiController]
[Route("api/supplements")]
public class SupplementsController(AppDbContext db, UserManager<AppUser> userManager) : ControllerBase
{
    public record SupplementRequest(
        [Required, MaxLength(80)] string Name,
        [MaxLength(80)] string? Amount,
        [Required, AllowedValues(IntakeTimes.Anytime, IntakeTimes.Morning, IntakeTimes.Afternoon, IntakeTimes.Evening)] string Time,
        [Range(0, 127)] int Days);

    public record IntakeRequest(bool Taken);

    public record ScheduleResponse(DateOnly From, string Name, string Amount, string Time, int Days);

    public record SupplementResponse(int Id, DateOnly? RemovedOn, List<ScheduleResponse> Schedule);

    public record IntakeResponse(int SupplementId, DateOnly Date, string Name, string Amount, string Time);

    public record WeekItemResponse(int SupplementId, string Name, string Amount, string Time, int Days);

    public record WeekResponse(DateOnly Start, DateOnly From, List<WeekItemResponse> Items);

    public record ListResponse(List<SupplementResponse> Supplements, List<WeekResponse> Weeks, List<IntakeResponse> Intakes);

    private string UserId => userManager.GetUserId(User)!;

    private IQueryable<Supplement> MySupplements => db.Supplements.Where(s => s.UserId == UserId);

    private IQueryable<SupplementWeek> MyWeeks => db.SupplementWeeks.Where(w => w.UserId == UserId);

    private IQueryable<SupplementIntake> MyIntakes => db.SupplementIntakes.Where(i => i.UserId == UserId);

    private static SupplementResponse ToResponse(Supplement supplement) =>
        new(supplement.Id, supplement.RemovedOn, supplement.Schedule
            .Select(s => new ScheduleResponse(s.From, s.Name, s.Amount, s.Time, s.Days))
            .ToList());

    private static SupplementSchedule ToSchedule(SupplementRequest request, DateOnly from) => new()
    {
        From = from,
        Name = request.Name.Trim(),
        Amount = request.Amount?.Trim() ?? "",
        Time = request.Time,
        Days = request.Days,
    };

    // GET /api/supplements - includes removed ones, which past checklists still need
    [HttpGet]
    public async Task<ListResponse> List()
    {
        List<Supplement> supplements = await MySupplements.AsNoTracking().OrderBy(s => s.Id).ToListAsync();
        List<SupplementWeek> weeks = await MyWeeks.AsNoTracking().ToListAsync();
        List<IntakeResponse> intakes = await MyIntakes
            .Select(i => new IntakeResponse(i.SupplementId, i.Date, i.Name, i.Amount, i.Time))
            .ToListAsync();

        return new ListResponse(
            supplements.Select(ToResponse).ToList(),
            weeks.Select(w => new WeekResponse(w.Start, w.From, w.Items
                .Select(i => new WeekItemResponse(i.SupplementId, i.Name, i.Amount, i.Time, i.Days))
                .ToList())).ToList(),
            intakes);
    }

    // POST /api/supplements
    [HttpPost]
    public async Task<ActionResult<SupplementResponse>> Create(SupplementRequest request)
    {
        Supplement supplement = new()
        {
            UserId = UserId,
            Schedule = [ToSchedule(request, ClientClock.Today(Request))],
        };

        db.Supplements.Add(supplement);
        await db.SaveChangesAsync();

        return ToResponse(supplement);
    }

    // PUT /api/supplements/5 - applies from today, earlier days keep the old schedule
    [HttpPut("{id:int}")]
    public async Task<ActionResult<SupplementResponse>> Update(int id, SupplementRequest request)
    {
        Supplement? supplement = await MySupplements.SingleOrDefaultAsync(s => s.Id == id && s.RemovedOn == null);
        if (supplement is null)
        {
            return Missing();
        }

        DateOnly today = ClientClock.Today(Request);
        supplement.Schedule = [.. supplement.Schedule.Where(s => s.From < today), ToSchedule(request, today)];

        List<SupplementWeek> week = await WeekPlans(ClientClock.Monday(today));
        if (Current(week, today) is SupplementWeek plan && plan.Items.Any(i => i.SupplementId == id))
        {
            SetPlan(week, ClientClock.Monday(today), today, plan.Items.Where(i => i.SupplementId != id));
        }

        await db.SaveChangesAsync();

        return ToResponse(supplement);
    }

    // DELETE /api/supplements/5 - takes it out of the routine from today, past intakes are kept
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<SupplementResponse>> Remove(int id)
    {
        Supplement? supplement = await MySupplements.SingleOrDefaultAsync(s => s.Id == id && s.RemovedOn == null);
        if (supplement is null)
        {
            return Missing();
        }

        supplement.RemovedOn = ClientClock.Today(Request);
        await db.SaveChangesAsync();

        return ToResponse(supplement);
    }

    // PUT /api/supplements/5/intakes/2026-01-05 - marks it taken or not taken on a day
    [HttpPut("{id:int}/intakes/{date}")]
    public async Task<IActionResult> Check(int id, DateOnly date, IntakeRequest request)
    {
        if (date > ClientClock.Today(Request))
        {
            return Problem("You can only check off today or an earlier date.", statusCode: StatusCodes.Status400BadRequest);
        }

        if (!request.Taken)
        {
            await MyIntakes.Where(i => i.SupplementId == id && i.Date == date).ExecuteDeleteAsync();
            return NoContent();
        }

        Supplement? supplement = await MySupplements.AsNoTracking().SingleOrDefaultAsync(s => s.Id == id);
        if (supplement is null)
        {
            return Missing();
        }

        if (await MyIntakes.AnyAsync(i => i.SupplementId == id && i.Date == date))
        {
            return NoContent();
        }

        SupplementWeek? week = Current(await WeekPlans(ClientClock.Monday(date)), date);
        SupplementSchedule? schedule = supplement.PlannedOn(date, week);
        if (schedule is null)
        {
            return Problem("This supplement was not scheduled for that day.", statusCode: StatusCodes.Status400BadRequest);
        }

        db.SupplementIntakes.Add(new SupplementIntake
        {
            UserId = UserId,
            SupplementId = id,
            Date = date,
            Name = schedule.Name,
            Amount = schedule.Amount,
            Time = schedule.Time,
        });
        await db.SaveChangesAsync();

        return NoContent();
    }

    [HttpPost("weeks/copy")]
    public async Task<ActionResult<ListResponse>> CopyWeek(CopyWeekRequest request)
    {
        DateOnly today = ClientClock.Today(Request);
        if (request.Check(today) is string error)
        {
            return Problem(error, statusCode: StatusCodes.Status400BadRequest);
        }

        List<Supplement> supplements = await MySupplements.AsNoTracking().Where(s => s.RemovedOn == null).ToListAsync();
        SupplementWeek? source = Current(await WeekPlans(request.From), request.From.AddDays(6));

        List<SupplementWeekItem> plan = supplements
            .Select(s => s.WeekItem(request.From, source))
            .OfType<SupplementWeekItem>()
            .ToList();

        if (plan.All(i => i.Days == 0))
        {
            return Problem("There are no supplements to copy in that week.", statusCode: StatusCodes.Status400BadRequest);
        }

        foreach (DateOnly start in request.Targets())
        {
            SetPlan(await WeekPlans(start), start, start < today ? today : start, plan);
        }

        await db.SaveChangesAsync();

        return await List();
    }

    [HttpDelete("weeks/{start}")]
    public async Task<ActionResult<ListResponse>> ResetWeek(DateOnly start)
    {
        DateOnly today = ClientClock.Today(Request);
        if (start < ClientClock.Monday(today))
        {
            return Problem("Past plans are locked to preserve history.", statusCode: StatusCodes.Status400BadRequest);
        }

        List<SupplementWeek> week = await WeekPlans(start);
        if (week.Count > 0)
        {
            SetPlan(week, start, start < today ? today : start, []);
            await db.SaveChangesAsync();
        }

        return await List();
    }

    private Task<List<SupplementWeek>> WeekPlans(DateOnly start) => MyWeeks.Where(w => w.Start == start).ToListAsync();

    private static SupplementWeek? Current(List<SupplementWeek> week, DateOnly date) =>
        week.Where(w => w.From <= date).MaxBy(w => w.From);

    private void SetPlan(List<SupplementWeek> week, DateOnly start, DateOnly from, IEnumerable<SupplementWeekItem> items)
    {
        SupplementWeek? plan = week.SingleOrDefault(w => w.From == from);
        if (plan is null)
        {
            plan = new SupplementWeek { UserId = UserId, Start = start, From = from };
            db.SupplementWeeks.Add(plan);
        }

        plan.Items = items.Select(i => i.Copy()).ToList();
    }

    private ObjectResult Missing() =>
        Problem("This supplement is no longer available.", statusCode: StatusCodes.Status404NotFound);
}
