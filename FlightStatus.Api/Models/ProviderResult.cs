namespace FlightStatus.Api.Models;

/// <summary>
/// Internal model returned by each provider after normalisation.
/// Null is returned when the provider has no data for the requested flight/date.
/// </summary>
public class ProviderResult
{
    /// <summary>Display name of the provider that produced this result.</summary>
    public required string ProviderName { get; init; }

    /// <summary>Unified flight status.</summary>
    public UnifiedFlightStatus Status { get; init; }

    public DateTime? ScheduledDeparture { get; init; }
    public DateTime? ActualDeparture { get; init; }
    public DateTime? ScheduledArrival { get; init; }
    public DateTime? ActualArrival { get; init; }

    /// <summary>Available from AeroTrack only.</summary>
    public string? Terminal { get; init; }

    /// <summary>Available from AeroTrack only.</summary>
    public string? Gate { get; init; }

    /// <summary>Available from AeroTrack only when status is Delayed.</summary>
    public string? DelayReason { get; init; }

    /// <summary>UTC timestamp of the provider's last data refresh.</summary>
    public DateTime LastUpdatedUtc { get; init; }
}
