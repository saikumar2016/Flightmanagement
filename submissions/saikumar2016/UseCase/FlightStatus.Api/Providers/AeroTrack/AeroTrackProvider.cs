using FlightStatus.Api.Models;
using FlightStatus.Api.Services;
using Microsoft.Extensions.Logging;

namespace FlightStatus.Api.Providers.AeroTrack;

/// <summary>
/// Stub implementation of the AeroTrack provider.
/// Returns deterministic hard-coded responses for a known set of flight numbers.
/// No real API is called.
/// </summary>
public sealed class AeroTrackProvider : IFlightStatusProvider
{
    public string ProviderName => "AeroTrack";

    private static readonly DateTime BaseDate = new DateTime(2026, 6, 29, 0, 0, 0, DateTimeKind.Utc);

    /// <summary>
    /// Deterministic stub data keyed by uppercase flight number.
    /// </summary>
    private static readonly Dictionary<string, AeroTrackResponse> StubData =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["BA123"] = new AeroTrackResponse
            {
                FlightCode = "BA123",
                FlightDate = "2026-06-29",
                FlightStatus = "DEPARTED_LATE",
                ScheduledDepartureTime = BaseDate.AddHours(10),
                ActualDepartureTime    = BaseDate.AddHours(10).AddMinutes(45),
                ScheduledArrivalTime   = BaseDate.AddHours(14),
                ActualArrivalTime      = BaseDate.AddHours(14).AddMinutes(50),
                TerminalInfo = "T2",
                GateInfo     = "G14",
                DelayReason  = "Late inbound aircraft",
                LastUpdated  = BaseDate.AddHours(11)
            },
            ["LH456"] = new AeroTrackResponse
            {
                FlightCode = "LH456",
                FlightDate = "2026-06-29",
                FlightStatus = "ON_TIME",
                ScheduledDepartureTime = BaseDate.AddHours(8),
                ActualDepartureTime    = BaseDate.AddHours(8).AddMinutes(5),
                ScheduledArrivalTime   = BaseDate.AddHours(11),
                ActualArrivalTime      = BaseDate.AddHours(11).AddMinutes(3),
                TerminalInfo = "T1",
                GateInfo     = "B22",
                LastUpdated  = BaseDate.AddHours(7).AddMinutes(10)
            },
            ["FR789"] = new AeroTrackResponse
            {
                FlightCode = "FR789",
                FlightDate = "2026-06-29",
                FlightStatus = "CANCELLED",
                ScheduledDepartureTime = BaseDate.AddHours(6),
                ScheduledArrivalTime   = BaseDate.AddHours(8).AddMinutes(30),
                TerminalInfo = "T3",
                GateInfo     = "C05",
                LastUpdated  = BaseDate.AddHours(6)
            }
            // EK001 and XX999 intentionally absent — provider returns null for those
        };

    private readonly IStatusNormalizer _normalizer;
    private readonly ILogger<AeroTrackProvider> _logger;

    public AeroTrackProvider(IStatusNormalizer normalizer, ILogger<AeroTrackProvider> logger)
    {
        _normalizer = normalizer;
        _logger = logger;
    }

    public Task<ProviderResult?> GetStatusAsync(
        string flightNumber,
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("AeroTrack queried for {FlightNumber} on {Date}", flightNumber, date);

        if (!StubData.TryGetValue(flightNumber, out var raw))
        {
            _logger.LogInformation("AeroTrack has no data for {FlightNumber}", flightNumber);
            return Task.FromResult<ProviderResult?>(null);
        }

        var unified = _normalizer.NormalizeAeroTrack(raw.FlightStatus);

        var result = new ProviderResult
        {
            ProviderName       = ProviderName,
            Status             = unified,
            ScheduledDeparture = raw.ScheduledDepartureTime,
            ActualDeparture    = raw.ActualDepartureTime,
            ScheduledArrival   = raw.ScheduledArrivalTime,
            ActualArrival      = raw.ActualArrivalTime,
            Terminal           = raw.TerminalInfo,
            Gate               = raw.GateInfo,
            DelayReason        = unified == UnifiedFlightStatus.Delayed ? raw.DelayReason : null,
            LastUpdatedUtc     = raw.LastUpdated
        };

        return Task.FromResult<ProviderResult?>(result);
    }
}
