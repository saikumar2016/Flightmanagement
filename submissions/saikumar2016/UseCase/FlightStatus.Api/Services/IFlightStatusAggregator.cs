using FlightStatus.Api.Models;

namespace FlightStatus.Api.Services;

/// <summary>
/// Aggregates results from all registered <see cref="Providers.IFlightStatusProvider"/> implementations
/// and applies provider-selection logic.
/// </summary>
public interface IFlightStatusAggregator
{
    /// <summary>
    /// Queries all providers in parallel, selects the best result, and returns a
    /// <see cref="FlightStatusResult"/> ready for the API response.
    /// </summary>
    Task<FlightStatusResult> GetAggregatedStatusAsync(
        string flightNumber,
        DateOnly date,
        CancellationToken cancellationToken = default);
}
