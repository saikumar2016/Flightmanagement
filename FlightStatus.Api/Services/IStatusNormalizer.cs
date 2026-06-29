using FlightStatus.Api.Models;

namespace FlightStatus.Api.Services;

/// <summary>
/// Maps provider-specific status vocabulary strings to the unified <see cref="UnifiedFlightStatus"/> enum.
/// </summary>
public interface IStatusNormalizer
{
    /// <summary>Maps an AeroTrack status string to the unified enum.</summary>
    UnifiedFlightStatus NormalizeAeroTrack(string rawStatus);

    /// <summary>Maps a QuickFlight status string to the unified enum.</summary>
    UnifiedFlightStatus NormalizeQuickFlight(string rawStatus);
}
