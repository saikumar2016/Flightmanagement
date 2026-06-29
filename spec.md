# Flight Status – Specification

> This document defines all data models, interfaces, and behavioural contracts **before** any implementation is written.

---

## Assumptions

1. **No real provider APIs are called.** Both AeroTrack and QuickFlight are stubbed with deterministic hard-coded responses for a fixed set of flight numbers.
2. **Date input is date-only** (`yyyy-MM-dd`). Times within provider responses are UTC.
3. **OnTime boundary is strict**: ≤ 15 minutes difference between scheduled and actual times = OnTime; > 15 minutes = Delayed.
4. **Provider selection**: When both providers return a result, the result with the **later `lastUpdatedUtc`** is preferred. When only one responds, that result is used. When neither responds, `Unknown` is returned with a descriptive message.
5. **Provider failure** (exception or timeout) is treated the same as no response — the other provider is still attempted.
6. **SQL Server / EF Core** is used to persist a `FlightQueryLog` for every API call (audit trail). LINQ is used for all data access.
7. **CORS** is configured to allow the Angular front-end (localhost:4200) to call the API.
8. **No authentication** is required for this prototype.
9. The Angular UI targets modern evergreen browsers (no IE support needed).
10. The `reflection.md` will be completed after first evaluator feedback.

---

## Unified Status Enum

```csharp
public enum UnifiedFlightStatus
{
    OnTime,    // Departing/arriving within 15 minutes of schedule
    Delayed,   // Departure or arrival pushed beyond 15 minutes
    Cancelled, // Flight will not operate
    Diverted,  // Flight landed at a different airport
    Unknown    // Provider returned no usable status
}
```

---

## Provider Result Model (internal – returned by each provider)

```csharp
public class ProviderResult
{
    public string ProviderName { get; set; }
    public UnifiedFlightStatus Status { get; set; }
    public DateTime? ScheduledDeparture { get; set; }
    public DateTime? ActualDeparture { get; set; }
    public DateTime? ScheduledArrival { get; set; }
    public DateTime? ActualArrival { get; set; }
    public string? Terminal { get; set; }   // AeroTrack only
    public string? Gate { get; set; }       // AeroTrack only
    public string? DelayReason { get; set; } // AeroTrack only
    public DateTime LastUpdatedUtc { get; set; }
}
```

---

## Unified API Response Model

```csharp
public class FlightStatusResult
{
    public string FlightNumber { get; set; }
    public string Date { get; set; }
    public UnifiedFlightStatus Status { get; set; }
    public DateTime? ScheduledDeparture { get; set; }
    public DateTime? ActualDeparture { get; set; }
    public DateTime? ScheduledArrival { get; set; }
    public DateTime? ActualArrival { get; set; }
    public string? Terminal { get; set; }
    public string? Gate { get; set; }
    public string? DelayReason { get; set; }
    public DateTime LastUpdatedUtc { get; set; }
    public string ProviderName { get; set; }
    public string? Message { get; set; }   // Populated when status = Unknown
}
```

---

## Provider Interface

```csharp
public interface IFlightStatusProvider
{
    /// <summary>Unique display name for this provider.</summary>
    string ProviderName { get; }

    /// <summary>
    /// Returns a normalised ProviderResult, or null if the provider
    /// has no data for the given flight/date combination.
    /// Implementations must not throw; exceptions are caught by the aggregator.
    /// </summary>
    Task<ProviderResult?> GetStatusAsync(string flightNumber, DateOnly date,
        CancellationToken cancellationToken = default);
}
```

---

## Aggregator Interface

```csharp
public interface IFlightStatusAggregator
{
    Task<FlightStatusResult> GetAggregatedStatusAsync(
        string flightNumber, DateOnly date,
        CancellationToken cancellationToken = default);
}
```

---

## Normalisation Rules

### AeroTrack Status Vocabulary → Unified

| AeroTrack value       | Unified        |
|-----------------------|----------------|
| `ON_TIME`             | OnTime         |
| `DELAYED`             | Delayed        |
| `DEPARTED_LATE`       | Delayed        |
| `ARRIVED_LATE`        | Delayed        |
| `CANCELLED`           | Cancelled      |
| `DIVERTED`            | Diverted       |
| _(anything else)_     | Unknown        |

### QuickFlight Status Vocabulary → Unified

| QuickFlight value     | Unified        |
|-----------------------|----------------|
| `ON_TIME`             | OnTime         |
| `ONTIME`              | OnTime         |
| `LATE`                | Delayed        |
| `DELAYED`             | Delayed        |
| `CANCELLED`           | Cancelled      |
| `DIVERTED`            | Diverted       |
| _(anything else)_     | Unknown        |

---

## Database Entity (EF Core)

```csharp
public class FlightQueryLog
{
    public int Id { get; set; }
    public string FlightNumber { get; set; }
    public DateOnly FlightDate { get; set; }
    public DateTime QueriedAtUtc { get; set; }
    public string ResultStatus { get; set; }
    public string? ProviderUsed { get; set; }
    public bool AeroTrackResponded { get; set; }
    public bool QuickFlightResponded { get; set; }
}
```

---

## API Endpoint

| Field         | Value                                                     |
|---------------|-----------------------------------------------------------|
| Method        | `GET`                                                     |
| Path          | `/flights/status`                                         |
| Query params  | `flightNumber` (required), `date` (required, yyyy-MM-dd)  |
| 200 response  | `FlightStatusResult` JSON                                 |
| 400 response  | Validation error when flightNumber or date is missing     |

---

## Stub Test Data

| Flight | AeroTrack response                                      | QuickFlight response               | Expected winner  |
|--------|---------------------------------------------------------|------------------------------------|------------------|
| BA123  | Delayed – updated 11:00 UTC                             | OnTime – updated 10:55 UTC         | AeroTrack (newer)|
| LH456  | OnTime – updated 07:10 UTC                              | OnTime – updated 07:05 UTC         | AeroTrack (newer)|
| FR789  | Cancelled – updated 06:00 UTC                           | null (no data)                     | AeroTrack        |
| EK001  | null (no data)                                          | Diverted – updated 13:30 UTC       | QuickFlight      |
| XX999  | null (no data)                                          | null (no data)                     | Unknown          |
