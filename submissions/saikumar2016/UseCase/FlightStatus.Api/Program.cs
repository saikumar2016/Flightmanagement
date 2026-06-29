using FlightStatus.Api.Data;
using FlightStatus.Api.Providers;
using FlightStatus.Api.Providers.AeroTrack;
using FlightStatus.Api.Providers.QuickFlight;
using FlightStatus.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Serialize enums as strings (e.g. "Delayed" not 1) so the Angular UI can consume them
builder.Services.ConfigureHttpJsonOptions(opts =>
    opts.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// ── Services ─────────────────────────────────────────────────────────────────

// Entity Framework Core — SQL Server
builder.Services.AddDbContext<FlightStatusDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("FlightStatusDb"),
        sql => sql.EnableRetryOnFailure(maxRetryCount: 3)));

// Status normaliser (singleton — stateless, no mutable state)
builder.Services.AddSingleton<IStatusNormalizer, StatusNormalizer>();

// Provider abstraction — both concrete types registered under the shared interface.
// The endpoint depends only on IFlightStatusAggregator; it never references concrete provider types.
builder.Services.AddScoped<IFlightStatusProvider, AeroTrackProvider>();
builder.Services.AddScoped<IFlightStatusProvider, QuickFlightProvider>();

// Aggregator
builder.Services.AddScoped<IFlightStatusAggregator, FlightStatusAggregator>();

// OpenAPI / Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "FlightStatus API", Version = "v1" });
});

// CORS — permit Angular dev server (localhost:4200)
const string CorsPolicyName = "AllowAngularDev";
builder.Services.AddCors(options =>
    options.AddPolicy(CorsPolicyName, policy =>
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()));

// ── App pipeline ─────────────────────────────────────────────────────────────

var app = builder.Build();

// Apply pending EF migrations on startup (dev convenience; use a migration script in production)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<FlightStatusDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(CorsPolicyName);
app.UseHttpsRedirection();

// ── Endpoints ─────────────────────────────────────────────────────────────────

/// <summary>
/// Returns the unified flight status for a given flight number and date.
/// Queries both providers in parallel, selects the most recent result,
/// and logs the query to SQL Server.
/// </summary>
app.MapGet("/flights/status", async (
    [FromQuery] string? flightNumber,
    [FromQuery] string? date,
    IFlightStatusAggregator aggregator,
    CancellationToken cancellationToken) =>
{
    // ── Input validation ───────────────────────────────────────────────────
    if (string.IsNullOrWhiteSpace(flightNumber))
        return Results.BadRequest(new { error = "flightNumber is required." });

    if (string.IsNullOrWhiteSpace(date))
        return Results.BadRequest(new { error = "date is required (yyyy-MM-dd)." });

    if (!DateOnly.TryParseExact(date, "yyyy-MM-dd", out var parsedDate))
        return Results.BadRequest(new { error = "date must be in yyyy-MM-dd format." });

    var result = await aggregator.GetAggregatedStatusAsync(
        flightNumber.Trim(), parsedDate, cancellationToken);

    return Results.Ok(result);
})
.WithName("GetFlightStatus")
.WithSummary("Look up unified flight status from all configured providers.")
.WithOpenApi();

// Health-check endpoint for liveness probes
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }))
   .WithName("HealthCheck")
   .ExcludeFromDescription();

app.Run();

// Expose Program for integration tests
public partial class Program { }
