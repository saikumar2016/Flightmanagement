using FlightStatus.Api.Models;

namespace FlightStatus.Api.Providers;

/// <summary>
/// Abstraction for a flight data provider. The endpoint depends only on this
/// interface; concrete implementations are registered via DI.
/// </summary>
public interface IFlightStatusProvider
{
    /// <summary>Unique display name for this provider.</summary>
    string ProviderName { get; }

    /// <summary>
    /// Fetches and normalises flight status for the given flight number and date.
    /// Returns <c>null</c> when the provider has no data for the combination.
    /// Implementations must swallow exceptions internally and return null on failure.
    /// </summary>
    Task<ProviderResult?> GetStatusAsync(
        string flightNumber,
        DateOnly date,
        CancellationToken cancellationToken = default);
}
