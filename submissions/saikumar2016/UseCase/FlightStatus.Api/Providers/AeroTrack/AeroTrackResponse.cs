namespace FlightStatus.Api.Providers.AeroTrack;

/// <summary>
/// Raw response shape returned by the AeroTrack API (verbose, provider-specific naming).
/// </summary>
internal sealed class AeroTrackResponse
{
    public string FlightCode { get; init; } = string.Empty;
    public string FlightDate { get; init; } = string.Empty;

    /// <summary>AeroTrack status vocabulary: ON_TIME, DELAYED, DEPARTED_LATE, ARRIVED_LATE, CANCELLED, DIVERTED.</summary>
    public string FlightStatus { get; init; } = string.Empty;

    public DateTime? ScheduledDepartureTime { get; init; }
    public DateTime? ActualDepartureTime { get; init; }
    public DateTime? ScheduledArrivalTime { get; init; }
    public DateTime? ActualArrivalTime { get; init; }
    public string? TerminalInfo { get; init; }
    public string? GateInfo { get; init; }
    public string? DelayReason { get; init; }
    public DateTime LastUpdated { get; init; }
}
