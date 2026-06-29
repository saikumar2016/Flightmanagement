using FlightStatus.Api.Models;
using FlightStatus.Api.Services;
using Xunit;

namespace FlightStatus.Tests;

/// <summary>
/// Unit tests for <see cref="StatusNormalizer"/> covering all vocabulary mappings
/// for both AeroTrack and QuickFlight providers.
/// </summary>
public class StatusNormalizerTests
{
    private readonly StatusNormalizer _sut = new();

    // ── AeroTrack mappings ────────────────────────────────────────────────────

    [Theory]
    [InlineData("ON_TIME",       UnifiedFlightStatus.OnTime)]
    [InlineData("DELAYED",       UnifiedFlightStatus.Delayed)]
    [InlineData("DEPARTED_LATE", UnifiedFlightStatus.Delayed)]
    [InlineData("ARRIVED_LATE",  UnifiedFlightStatus.Delayed)]
    [InlineData("CANCELLED",     UnifiedFlightStatus.Cancelled)]
    [InlineData("DIVERTED",      UnifiedFlightStatus.Diverted)]
    [InlineData("UNKNOWN_VAL",   UnifiedFlightStatus.Unknown)]
    [InlineData("",              UnifiedFlightStatus.Unknown)]
    public void NormalizeAeroTrack_MapsCorrectly(string raw, UnifiedFlightStatus expected)
    {
        var result = _sut.NormalizeAeroTrack(raw);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void NormalizeAeroTrack_IsCaseInsensitive()
    {
        Assert.Equal(UnifiedFlightStatus.OnTime, _sut.NormalizeAeroTrack("on_time"));
        Assert.Equal(UnifiedFlightStatus.Cancelled, _sut.NormalizeAeroTrack("cancelled".ToUpper()));
    }

    // ── QuickFlight mappings ──────────────────────────────────────────────────

    [Theory]
    [InlineData("ON_TIME",   UnifiedFlightStatus.OnTime)]
    [InlineData("ONTIME",    UnifiedFlightStatus.OnTime)]
    [InlineData("LATE",      UnifiedFlightStatus.Delayed)]
    [InlineData("DELAYED",   UnifiedFlightStatus.Delayed)]
    [InlineData("CANCELLED", UnifiedFlightStatus.Cancelled)]
    [InlineData("DIVERTED",  UnifiedFlightStatus.Diverted)]
    [InlineData("UNKNOWN",   UnifiedFlightStatus.Unknown)]
    [InlineData("",          UnifiedFlightStatus.Unknown)]
    public void NormalizeQuickFlight_MapsCorrectly(string raw, UnifiedFlightStatus expected)
    {
        var result = _sut.NormalizeQuickFlight(raw);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void NormalizeQuickFlight_IsCaseInsensitive()
    {
        Assert.Equal(UnifiedFlightStatus.OnTime, _sut.NormalizeQuickFlight("ontime"));
        Assert.Equal(UnifiedFlightStatus.Delayed, _sut.NormalizeQuickFlight("Late"));
    }
}
