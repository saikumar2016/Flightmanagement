using FlightStatus.Api.Models;
using FlightStatus.Api.Services;
using Microsoft.Extensions.Logging;

namespace FlightStatus.Api.Providers.QuickFlight;

/// <summary>
/// Stub implementation of the QuickFlight provider.
/// Returns minimal status data (no terminal, gate, or delay reason).
/// Returns deterministic hard-coded responses for a known set of flight numbers.
/// No real API is called.
/// </summary>
public sealed class QuickFlightProvider : IFlightStatusProvider
{
    public string ProviderName => "QuickFlight";

    private static readonly DateTime BaseDate = new DateTime(2026, 6, 29, 0, 0, 0, DateTimeKind.Utc);

    /// <summary>
    /// Deterministic stub data keyed by uppercase flight number.
    /// </summary>
    private static readonly Dictionary<string, QuickFlightResponse> StubData =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["BA123"] = new QuickFlightResponse
            {
                Flight    = "BA123",
                Date      = "2026-06-29",
                Status    = "ON_TIME",           // QuickFlight sees it as on-time (older data)
                SchedDep  = BaseDate.AddHours(10),
                SchedArr  = BaseDate.AddHours(14),
                UpdatedAt = BaseDate.AddHours(10).AddMinutes(55)  // older than AeroTrack 11:00
            },
            ["LH456"] = new QuickFlightResponse
            {
                Flight    = "LH456",
                Date      = "2026-06-29",
                Status    = "ON_TIME",
                SchedDep  = BaseDate.AddHours(8),
                SchedArr  = BaseDate.AddHours(11),
                UpdatedAt = BaseDate.AddHours(7).AddMinutes(5)    // older than AeroTrack 07:10
            },
            ["EK001"] = new QuickFlightResponse
            {
                Flight    = "EK001",
                Date      = "2026-06-29",
                Status    = "DIVERTED",
                SchedDep  = BaseDate.AddHours(13),
                SchedArr  = BaseDate.AddHours(17),
                UpdatedAt = BaseDate.AddHours(13).AddMinutes(30)
            }
            // FR789 and XX999 intentionally absent — provider returns null for those
        };

    private readonly IStatusNormalizer _normalizer;
    private readonly ILogger<QuickFlightProvider> _logger;

    public QuickFlightProvider(IStatusNormalizer normalizer, ILogger<QuickFlightProvider> logger)
    {
        _normalizer = normalizer;
        _logger = logger;
    }

    public Task<ProviderResult?> GetStatusAsync(
        string flightNumber,
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("QuickFlight queried for {FlightNumber} on {Date}", flightNumber, date);

        if (!StubData.TryGetValue(flightNumber, out var raw))
        {
            _logger.LogInformation("QuickFlight has no data for {FlightNumber}", flightNumber);
            return Task.FromResult<ProviderResult?>(null);
        }

        var unified = _normalizer.NormalizeQuickFlight(raw.Status);

        var result = new ProviderResult
        {
            ProviderName       = ProviderName,
            Status             = unified,
            ScheduledDeparture = raw.SchedDep,
            ActualDeparture    = null,           // QuickFlight does not provide actual times
            ScheduledArrival   = raw.SchedArr,
            ActualArrival      = null,
            Terminal           = null,           // QuickFlight does not provide terminal
            Gate               = null,           // QuickFlight does not provide gate
            DelayReason        = null,           // QuickFlight does not provide delay reason
            LastUpdatedUtc     = raw.UpdatedAt
        };

        return Task.FromResult<ProviderResult?>(result);
    }
}
