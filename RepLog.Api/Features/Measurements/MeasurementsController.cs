using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepLog.Api.Data;

namespace RepLog.Api.Features.Measurements;

[ApiController]
[Route("api/measurements")]
public class MeasurementsController(AppDbContext db, UserManager<AppUser> userManager) : ControllerBase
{
    public record MeasurementRequest(
        [Required, AllowedValues(Metrics.Weight, Metrics.Arm, Metrics.Thigh, Metrics.Forearm, Metrics.Chest, Metrics.Waist, Metrics.Calf)] string Metric,
        DateOnly Date,
        [Range(0.1, 999)] double Value);

    public record MeasurementResponse(int Id, string Metric, DateOnly Date, double Value);

    private string UserId => userManager.GetUserId(User)!;

    private IQueryable<Measurement> MyMeasurements => db.Measurements.Where(m => m.UserId == UserId);

    // GET /api/measurements - oldest first
    [HttpGet]
    public async Task<List<MeasurementResponse>> List() =>
        await MyMeasurements
            .OrderBy(m => m.Date)
            .Select(m => new MeasurementResponse(m.Id, m.Metric, m.Date, m.Value))
            .ToListAsync();

    // PUT /api/measurements - logging the same metric twice on a day replaces the first value
    [HttpPut]
    public async Task<ActionResult<MeasurementResponse>> Save(MeasurementRequest request)
    {
        if (request.Date.Year < 2000 || request.Date > ClientClock.Today(Request))
        {
            return Problem("Choose today or an earlier date.", statusCode: StatusCodes.Status400BadRequest);
        }

        Measurement? measurement = await MyMeasurements
            .SingleOrDefaultAsync(m => m.Metric == request.Metric && m.Date == request.Date);

        if (measurement is null)
        {
            measurement = new Measurement { UserId = UserId, Metric = request.Metric, Date = request.Date };
            db.Measurements.Add(measurement);
        }

        measurement.Value = Math.Round(request.Value, 2);
        await db.SaveChangesAsync();

        return new MeasurementResponse(measurement.Id, measurement.Metric, measurement.Date, measurement.Value);
    }
}
