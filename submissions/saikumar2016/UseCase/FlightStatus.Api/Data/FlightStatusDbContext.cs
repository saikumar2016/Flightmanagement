using FlightStatus.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace FlightStatus.Api.Data;

/// <summary>
/// Entity Framework Core DbContext for the FlightStatus application.
/// Manages the <see cref="FlightQueryLog"/> audit table in SQL Server.
/// </summary>
public class FlightStatusDbContext : DbContext
{
    public FlightStatusDbContext(DbContextOptions<FlightStatusDbContext> options)
        : base(options)
    {
    }

    public DbSet<FlightQueryLog> FlightQueryLogs => Set<FlightQueryLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<FlightQueryLog>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.FlightNumber)
                  .HasMaxLength(10)
                  .IsRequired();

            entity.Property(e => e.ResultStatus)
                  .HasMaxLength(20)
                  .IsRequired();

            entity.Property(e => e.ProviderUsed)
                  .HasMaxLength(50);

            // Index for efficient query-history lookups by flight number and date
            entity.HasIndex(e => new { e.FlightNumber, e.FlightDate })
                  .HasDatabaseName("IX_FlightQueryLogs_FlightNumber_FlightDate");
        });
    }
}
