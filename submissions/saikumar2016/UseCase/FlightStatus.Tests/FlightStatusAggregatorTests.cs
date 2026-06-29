using FlightStatus.Api.Data;
using FlightStatus.Api.Models;
using FlightStatus.Api.Providers;
using FlightStatus.Api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace FlightStatus.Tests;

/// <summary>
/// Unit tests for <see cref="FlightStatusAggregator"/> covering provider-selection logic:
/// — both providers respond → prefer the one with the later lastUpdatedUtc
/// — only one provider responds → use that one
/// — neither provider responds → return Unknown with a message
/// </summary>
public class FlightStatusAggregatorTests
{
    private static readonly DateOnly TestDate = new(2026, 6, 29);
    private const string FlightNumber = "TS001";

    private static FlightStatusDbContext CreateInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<FlightStatusDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new FlightStatusDbContext(options);
    }

    private static FlightStatusAggregator CreateAggregator(
        IEnumerable<IFlightStatusProvider> providers,
        FlightStatusDbContext db)
        => new(providers, db, NullLogger<FlightStatusAggregator>.Instance);

    // ── Both providers respond ────────────────────────────────────────────────

    [Fact]
    public async Task BothRespond_ReturnsProviderWithLatestTimestamp()
    {
        var olderResult = new ProviderResult
        {
            ProviderName   = "ProviderA",
            Status         = UnifiedFlightStatus.OnTime,
            LastUpdatedUtc = new DateTime(2026, 6, 29, 10, 0, 0, DateTimeKind.Utc)
        };

        var newerResult = new ProviderResult
        {
            ProviderName   = "ProviderB",
            Status         = UnifiedFlightStatus.Delayed,
            LastUpdatedUtc = new DateTime(2026, 6, 29, 11, 0, 0, DateTimeKind.Utc)
        };

        var providerA = CreateProvider("ProviderA", olderResult);
        var providerB = CreateProvider("ProviderB", newerResult);

        using var db = CreateInMemoryDb();
        var aggregator = CreateAggregator([providerA.Object, providerB.Object], db);

        var result = await aggregator.GetAggregatedStatusAsync(FlightNumber, TestDate);

        Assert.Equal("ProviderB", result.ProviderName);
        Assert.Equal(UnifiedFlightStatus.Delayed, result.Status);
    }

    // ── Only one provider responds ────────────────────────────────────────────

    [Fact]
    public async Task OnlyOneResponds_ReturnsThatProviderResult()
    {
        var onlyResult = new ProviderResult
        {
            ProviderName   = "ProviderA",
            Status         = UnifiedFlightStatus.Cancelled,
            LastUpdatedUtc = new DateTime(2026, 6, 29, 9, 0, 0, DateTimeKind.Utc)
        };

        var providerA = CreateProvider("ProviderA", onlyResult);
        var providerB = CreateProvider("ProviderB", null);  // returns no data

        using var db = CreateInMemoryDb();
        var aggregator = CreateAggregator([providerA.Object, providerB.Object], db);

        var result = await aggregator.GetAggregatedStatusAsync(FlightNumber, TestDate);

        Assert.Equal("ProviderA", result.ProviderName);
        Assert.Equal(UnifiedFlightStatus.Cancelled, result.Status);
    }

    // ── Neither provider responds ─────────────────────────────────────────────

    [Fact]
    public async Task NeitherResponds_ReturnsUnknownWithMessage()
    {
        var providerA = CreateProvider("ProviderA", null);
        var providerB = CreateProvider("ProviderB", null);

        using var db = CreateInMemoryDb();
        var aggregator = CreateAggregator([providerA.Object, providerB.Object], db);

        var result = await aggregator.GetAggregatedStatusAsync(FlightNumber, TestDate);

        Assert.Equal(UnifiedFlightStatus.Unknown, result.Status);
        Assert.NotNull(result.Message);
        Assert.Equal("None", result.ProviderName);
    }

    // ── Query log is persisted ────────────────────────────────────────────────

    [Fact]
    public async Task QueryLogIsPersisted_AfterSuccessfulCall()
    {
        var providerResult = new ProviderResult
        {
            ProviderName   = "ProviderA",
            Status         = UnifiedFlightStatus.OnTime,
            LastUpdatedUtc = DateTime.UtcNow
        };

        var provider = CreateProvider("ProviderA", providerResult);

        using var db = CreateInMemoryDb();
        var aggregator = CreateAggregator([provider.Object], db);

        await aggregator.GetAggregatedStatusAsync(FlightNumber, TestDate);

        // Use LINQ to verify the log entry was persisted
        var log = await db.FlightQueryLogs
            .Where(l => l.FlightNumber == FlightNumber && l.FlightDate == TestDate)
            .FirstOrDefaultAsync();

        Assert.NotNull(log);
        Assert.Equal("OnTime", log.ResultStatus);
    }

    // ── Provider throws — other provider still used ───────────────────────────

    [Fact]
    public async Task ProviderThrows_OtherProviderResultStillUsed()
    {
        var goodResult = new ProviderResult
        {
            ProviderName   = "GoodProvider",
            Status         = UnifiedFlightStatus.Diverted,
            LastUpdatedUtc = DateTime.UtcNow
        };

        var faultyProvider = new Mock<IFlightStatusProvider>();
        faultyProvider.Setup(p => p.ProviderName).Returns("FaultyProvider");
        faultyProvider
            .Setup(p => p.GetStatusAsync(It.IsAny<string>(), It.IsAny<DateOnly>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new HttpRequestException("Simulated network error"));

        var goodProvider = CreateProvider("GoodProvider", goodResult);

        using var db = CreateInMemoryDb();
        var aggregator = CreateAggregator([faultyProvider.Object, goodProvider.Object], db);

        var result = await aggregator.GetAggregatedStatusAsync(FlightNumber, TestDate);

        Assert.Equal("GoodProvider", result.ProviderName);
        Assert.Equal(UnifiedFlightStatus.Diverted, result.Status);
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private static Mock<IFlightStatusProvider> CreateProvider(string name, ProviderResult? returnValue)
    {
        var mock = new Mock<IFlightStatusProvider>();
        mock.Setup(p => p.ProviderName).Returns(name);
        mock.Setup(p => p.GetStatusAsync(
                It.IsAny<string>(),
                It.IsAny<DateOnly>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(returnValue);
        return mock;
    }
}
