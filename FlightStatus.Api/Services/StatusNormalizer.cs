using FlightStatus.Api.Models;

namespace FlightStatus.Api.Services;

/// <summary>
/// Concrete normaliser that maps provider-specific status strings to <see cref="UnifiedFlightStatus"/>.
/// Comparison is case-insensitive.
/// </summary>
public sealed class StatusNormalizer : IStatusNormalizer
{
    /// <inheritdoc />
    public UnifiedFlightStatus NormalizeAeroTrack(string rawStatus) =>
        rawStatus?.ToUpperInvariant() switch
        {
            "ON_TIME"       => UnifiedFlightStatus.OnTime,
            "DELAYED"       => UnifiedFlightStatus.Delayed,
            "DEPARTED_LATE" => UnifiedFlightStatus.Delayed,
            "ARRIVED_LATE"  => UnifiedFlightStatus.Delayed,
            "CANCELLED"     => UnifiedFlightStatus.Cancelled,
            "DIVERTED"      => UnifiedFlightStatus.Diverted,
            _               => UnifiedFlightStatus.Unknown
        };

    /// <inheritdoc />
    public UnifiedFlightStatus NormalizeQuickFlight(string rawStatus) =>
        rawStatus?.ToUpperInvariant() switch
        {
            "ON_TIME"   => UnifiedFlightStatus.OnTime,
            "ONTIME"    => UnifiedFlightStatus.OnTime,
            "LATE"      => UnifiedFlightStatus.Delayed,
            "DELAYED"   => UnifiedFlightStatus.Delayed,
            "CANCELLED" => UnifiedFlightStatus.Cancelled,
            "DIVERTED"  => UnifiedFlightStatus.Diverted,
            _           => UnifiedFlightStatus.Unknown
        };
}
