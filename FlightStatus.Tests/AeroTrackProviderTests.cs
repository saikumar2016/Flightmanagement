using FlightStatus.Api.Models;
using FlightStatus.Api.Providers.AeroTrack;
using FlightStatus.Api.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace FlightStatus.Tests;

/// <summary>
/// Unit tests for <see cref="AeroTrackProvider"/> stub implementation.
/// </summary>
public class AeroTrackProviderTests
{
    private readonly AeroTrackProvider _sut;

    public AeroTrackProviderTests()
    {
        _sut = new AeroTrackProvider(new StatusNormalizer(), NullLogger<AeroTrackProvider>.Instance);
    }

    [Fact]
    public async Task KnownFlight_BA123_ReturnsDelayed()
    {
        var result = await _sut.GetStatusAsync("BA123", new DateOnly(2026, 6, 29));

        Assert.NotNull(result);
        Assert.Equal(UnifiedFlightStatus.Delayed, result.Status);
        Assert.Equal("AeroTrack", result.ProviderName);
        Assert.Equal("T2", result.Terminal);
        Assert.Equal("G14", result.Gate);
        Assert.NotNull(result.DelayReason);
    }

    [Fact]
    public async Task KnownFlight_LH456_ReturnsOnTime()
    {
        var result = await _sut.GetStatusAsync("LH456", new DateOnly(2026, 6, 29));

        Assert.NotNull(result);
        Assert.Equal(UnifiedFlightStatus.OnTime, result.Status);
        Assert.Null(result.DelayReason);  // no delay reason for on-time flights
    }

    [Fact]
    public async Task KnownFlight_FR789_ReturnsCancelled()
    {
        var result = await _sut.GetStatusAsync("FR789", new DateOnly(2026, 6, 29));

        Assert.NotNull(result);
        Assert.Equal(UnifiedFlightStatus.Cancelled, result.Status);
    }

    [Fact]
    public async Task UnknownFlight_ReturnsNull()
    {
        var result = await _sut.GetStatusAsync("XX999", new DateOnly(2026, 6, 29));
        Assert.Null(result);
    }

    [Fact]
    public async Task FlightLookup_IsCaseInsensitive()
    {
        var lower = await _sut.GetStatusAsync("ba123", new DateOnly(2026, 6, 29));
        var upper = await _sut.GetStatusAsync("BA123", new DateOnly(2026, 6, 29));

        Assert.NotNull(lower);
        Assert.Equal(lower!.Status, upper!.Status);
    }
}
