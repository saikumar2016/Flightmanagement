namespace FlightStatus.Api.Providers.QuickFlight;

/// <summary>
/// Raw response shape returned by the QuickFlight API (minimal, provider-specific naming).
/// </summary>
internal sealed class QuickFlightResponse
{
    public string Flight { get; init; } = string.Empty;
    public string Date { get; init; } = string.Empty;

    /// <summary>QuickFlight status vocabulary: ON_TIME, ONTIME, LATE, DELAYED, CANCELLED, DIVERTED.</summary>
    public string Status { get; init; } = string.Empty;

    public DateTime? SchedDep { get; init; }
    public DateTime? SchedArr { get; init; }
    public DateTime UpdatedAt { get; init; }
}
