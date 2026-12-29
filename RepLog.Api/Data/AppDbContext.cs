using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using RepLog.Api.Features.Auth;
using RepLog.Api.Features.Measurements;
using RepLog.Api.Features.Supplements;
using RepLog.Api.Features.Training;

namespace RepLog.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<AppUser>(options)
{
    public DbSet<InviteKey> InviteKeys => Set<InviteKey>();
    public DbSet<TrainingWeek> TrainingWeeks => Set<TrainingWeek>();
    public DbSet<Measurement> Measurements => Set<Measurement>();
    public DbSet<Supplement> Supplements => Set<Supplement>();
    public DbSet<SupplementWeek> SupplementWeeks => Set<SupplementWeek>();
    public DbSet<SupplementIntake> SupplementIntakes => Set<SupplementIntake>();

    // SQLite doesn't store DateTimeKind, so every DateTime read from the database is marked as UTC
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        configurationBuilder.Properties<DateTime?>().HaveConversion<UtcDateTimeConverter>();
    }

    private class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
        value => value.ToUniversalTime(),
        value => DateTime.SpecifyKind(value, DateTimeKind.Utc));

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<AppUser>(user =>
        {
            user.Property(u => u.DisplayName).HasMaxLength(100);
        });

        builder.Entity<IdentityRole>().HasData(new IdentityRole
        {
            Id = AppRoles.AdminId,
            Name = AppRoles.Admin,
            NormalizedName = AppRoles.Admin.ToUpperInvariant(),
            ConcurrencyStamp = AppRoles.AdminId,
        });

        builder.Entity<InviteKey>(invite =>
        {
            invite.HasIndex(i => i.KeyHash).IsUnique();
            invite.Property(i => i.Note).HasMaxLength(200);
            invite.HasOne<AppUser>().WithMany().HasForeignKey(i => i.CreatedByUserId).OnDelete(DeleteBehavior.SetNull);
            invite.HasOne<AppUser>().WithMany().HasForeignKey(i => i.UsedByUserId).OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<TrainingWeek>(week =>
        {
            week.Property(w => w.Repeat).HasMaxLength(10);
            week.OwnsMany(w => w.Days, days => days.ToJson());
            week.HasIndex(w => new { w.UserId, w.Start }).IsUnique();
            week.HasOne<AppUser>().WithMany().HasForeignKey(w => w.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Measurement>(measurement =>
        {
            measurement.Property(m => m.Metric).HasMaxLength(10);
            measurement.HasIndex(m => new { m.UserId, m.Metric, m.Date }).IsUnique();
            measurement.HasOne<AppUser>().WithMany().HasForeignKey(m => m.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Supplement>(supplement =>
        {
            supplement.OwnsMany(s => s.Schedule, schedule => schedule.ToJson());
            supplement.HasIndex(s => s.UserId);
            supplement.HasOne<AppUser>().WithMany().HasForeignKey(s => s.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<SupplementWeek>(week =>
        {
            week.OwnsMany(w => w.Items, items => items.ToJson());
            week.HasIndex(w => new { w.UserId, w.Start, w.From }).IsUnique();
            week.HasOne<AppUser>().WithMany().HasForeignKey(w => w.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<SupplementIntake>(intake =>
        {
            intake.Property(i => i.Name).HasMaxLength(80);
            intake.Property(i => i.Amount).HasMaxLength(80);
            intake.Property(i => i.Time).HasMaxLength(10);
            intake.HasIndex(i => new { i.SupplementId, i.Date }).IsUnique();
            intake.HasIndex(i => i.UserId);
            intake.HasOne<AppUser>().WithMany().HasForeignKey(i => i.UserId).OnDelete(DeleteBehavior.Cascade);
            intake.HasOne<Supplement>().WithMany().HasForeignKey(i => i.SupplementId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
