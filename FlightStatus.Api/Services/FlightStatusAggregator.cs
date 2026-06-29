using FlightStatus.Api.Data;
using FlightStatus.Api.Data.Entities;
using FlightStatus.Api.Models;
using FlightStatus.Api.Providers;
using Microsoft.Extensions.Logging;

namespace FlightStatus.Api.Services;

/// <summary>
/// Queries all registered providers in parallel, selects the best result using
/// provider-selection rules, persists the query log via EF Core, and returns
/// a unified <see cref="FlightStatusResult"/>.
/// </summary>
public sealed class FlightStatusAggregator : IFlightStatusAggregator
{
    private readonly IEnumerable<IFlightStatusProvider> _providers;
    private readonly FlightStatusDbContext _dbContext;
    private readonly ILogger<FlightStatusAggregator> _logger;

    public FlightStatusAggregator(
        IEnumerable<IFlightStatusProvider> providers,
        FlightStatusDbContext dbContext,
        ILogger<FlightStatusAggregator> logger)
    {
        _providers = providers;
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<FlightStatusResult> GetAggregatedStatusAsync(
        string flightNumber,
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        // Query all providers in parallel, catching any individual exceptions
        var providerTasks = _providers
            .Select(p => SafeGetAsync(p, flightNumber, date, cancellationToken))
            .ToList();

        var providerResults = await Task.WhenAll(providerTasks);

        // Filter out null (no data) results and select the one with the latest timestamp
        var validResults = providerResults
            .Where(r => r != null)
            .OrderByDescending(r => r!.LastUpdatedUtc)
            .ToList();

        var chosen = validResults.FirstOrDefault();

        // Track which named providers responded for logging
        var respondedNames = validResults.Select(r => r!.ProviderName).ToHashSet(StringComparer.OrdinalIgnoreCase);
        bool aeroTrackResponded  = respondedNames.Contains("AeroTrack");
        bool quickFlightResponded = respondedNames.Contains("QuickFlight");

        FlightStatusResult result;

        if (chosen is not null)
        {
            _logger.LogInformation(
                "Using {Provider} result for {FlightNumber} (status={Status}, updatedAt={Updated})",
                chosen.ProviderName, flightNumber, chosen.Status, chosen.LastUpdatedUtc);

            result = new FlightStatusResult
            {
                FlightNumber       = flightNumber.ToUpperInvariant(),
                Date               = date.ToString("yyyy-MM-dd"),
                Status             = chosen.Status,
                ScheduledDeparture = chosen.ScheduledDeparture,
                ActualDeparture    = chosen.ActualDeparture,
                ScheduledArrival   = chosen.ScheduledArrival,
                ActualArrival      = chosen.ActualArrival,
                Terminal           = chosen.Terminal,
                Gate               = chosen.Gate,
                DelayReason        = chosen.DelayReason,
                LastUpdatedUtc     = chosen.LastUpdatedUtc,
                ProviderName       = chosen.ProviderName,
                Message            = null
            };
        }
        else
        {
            _logger.LogWarning("No provider returned data for {FlightNumber} on {Date}", flightNumber, date);

            result = new FlightStatusResult
            {
                FlightNumber   = flightNumber.ToUpperInvariant(),
                Date           = date.ToString("yyyy-MM-dd"),
                Status         = UnifiedFlightStatus.Unknown,
                LastUpdatedUtc = DateTime.UtcNow,
                ProviderName   = "None",
                Message        = $"No flight data available for {flightNumber.ToUpperInvariant()} on {date:yyyy-MM-dd}."
            };
        }

        // Persist query log using EF Core + LINQ
        await PersistQueryLogAsync(flightNumber, date, result, aeroTrackResponded, quickFlightResponded, cancellationToken);

        return result;
    }

    private async Task PersistQueryLogAsync(
        string flightNumber,
        DateOnly date,
        FlightStatusResult result,
        bool aeroTrackResponded,
        bool quickFlightResponded,
        CancellationToken cancellationToken)
    {
        try
        {
            var log = new FlightQueryLog
            {
                FlightNumber          = flightNumber.ToUpperInvariant(),
                FlightDate            = date,
                QueriedAtUtc          = DateTime.UtcNow,
                ResultStatus          = result.Status.ToString(),
                ProviderUsed          = result.ProviderName,
                AeroTrackResponded    = aeroTrackResponded,
                QuickFlightResponded  = quickFlightResponded
            };

            _dbContext.FlightQueryLogs.Add(log);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            // Logging failure must never break the API response
            _logger.LogError(ex, "Failed to persist flight query log for {FlightNumber}", flightNumber);
        }
    }

    private async Task<ProviderResult?> SafeGetAsync(
        IFlightStatusProvider provider,
        string flightNumber,
        DateOnly date,
        CancellationToken cancellationToken)
    {
        try
        {
            return await provider.GetStatusAsync(flightNumber, date, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Provider {Provider} threw an exception for {FlightNumber}", provider.ProviderName, flightNumber);
            return null;
        }
    }
}
