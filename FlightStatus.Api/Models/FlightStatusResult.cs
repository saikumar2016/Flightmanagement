namespace FlightStatus.Api.Models;

/// <summary>
/// Unified API response model returned to the caller.
/// </summary>
public class FlightStatusResult
{
    public required string FlightNumber { get; init; }
    public required string Date { get; init; }
    public UnifiedFlightStatus Status { get; init; }

    public DateTime? ScheduledDeparture { get; init; }
    public DateTime? ActualDeparture { get; init; }
    public DateTime? ScheduledArrival { get; init; }
    public DateTime? ActualArrival { get; init; }

    /// <summary>AeroTrack only. Null when sourced from QuickFlight.</summary>
    public string? Terminal { get; init; }

    /// <summary>AeroTrack only. Null when sourced from QuickFlight.</summary>
    public string? Gate { get; init; }

    /// <summary>AeroTrack only, populated when Delayed. Null otherwise.</summary>
    public string? DelayReason { get; init; }

    public DateTime LastUpdatedUtc { get; init; }

    /// <summary>Name of the provider whose data was used.</summary>
    public required string ProviderName { get; init; }

    /// <summary>Human-readable message; populated when Status is Unknown.</summary>
    public string? Message { get; init; }
}
