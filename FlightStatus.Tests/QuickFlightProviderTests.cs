using FlightStatus.Api.Models;
using FlightStatus.Api.Providers.QuickFlight;
using FlightStatus.Api.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace FlightStatus.Tests;

/// <summary>
/// Unit tests for <see cref="QuickFlightProvider"/> stub implementation.
/// </summary>
public class QuickFlightProviderTests
{
    private readonly QuickFlightProvider _sut;

    public QuickFlightProviderTests()
    {
        _sut = new QuickFlightProvider(new StatusNormalizer(), NullLogger<QuickFlightProvider>.Instance);
    }

    [Fact]
    public async Task KnownFlight_EK001_ReturnsDiverted()
    {
        var result = await _sut.GetStatusAsync("EK001", new DateOnly(2026, 6, 29));

        Assert.NotNull(result);
        Assert.Equal(UnifiedFlightStatus.Diverted, result.Status);
        Assert.Equal("QuickFlight", result.ProviderName);
    }

    [Fact]
    public async Task KnownFlight_BA123_ReturnsOnTime()
    {
        var result = await _sut.GetStatusAsync("BA123", new DateOnly(2026, 6, 29));

        Assert.NotNull(result);
        Assert.Equal(UnifiedFlightStatus.OnTime, result.Status);
    }

    [Fact]
    public async Task QuickFlightResult_HasNoGateOrTerminal()
    {
        var result = await _sut.GetStatusAsync("BA123", new DateOnly(2026, 6, 29));

        Assert.NotNull(result);
        Assert.Null(result.Gate);
        Assert.Null(result.Terminal);
        Assert.Null(result.DelayReason);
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
        var lower = await _sut.GetStatusAsync("ek001", new DateOnly(2026, 6, 29));
        var upper = await _sut.GetStatusAsync("EK001", new DateOnly(2026, 6, 29));

        Assert.NotNull(lower);
        Assert.Equal(lower!.Status, upper!.Status);
    }
}
