namespace FlightStatus.Api.Data.Entities;

/// <summary>
/// Audit log record for every flight status query received by the API.
/// Persisted to SQL Server via Entity Framework Core.
/// </summary>
public class FlightQueryLog
{
    public int Id { get; set; }

    /// <summary>Uppercased flight number, e.g. BA123.</summary>
    public required string FlightNumber { get; set; }

    public DateOnly FlightDate { get; set; }

    /// <summary>UTC timestamp when the query was received.</summary>
    public DateTime QueriedAtUtc { get; set; }

    /// <summary>String representation of the unified status returned.</summary>
    public required string ResultStatus { get; set; }

    /// <summary>Name of the provider whose result was used; "None" when both failed.</summary>
    public string? ProviderUsed { get; set; }

    public bool AeroTrackResponded { get; set; }
    public bool QuickFlightResponded { get; set; }
}
