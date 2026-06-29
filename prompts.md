# Prompts Log

This file captures all significant GitHub Copilot prompts used during development, along with notes on what was accepted, rejected, or modified.

---

## 1 – Project Scaffolding

**Prompt:**
> Read the attached PDF brief and create a full-stack Flight Status solution using .NET 9 Minimal API, Angular, SQL Server, LINQ, and Entity Framework Core. Follow the submission structure in the brief.

**Accepted:** Full project structure plan, spec.md outline, folder organisation.  
**Modified:** Added EF Core audit logging (not in brief, but naturally fits the SQL Server requirement).

---

## 2 – spec.md

**Prompt:**
> Create spec.md defining all data models, enums, interfaces, and normalisation rules before writing any implementation code.

**Accepted:** Full spec including `UnifiedFlightStatus` enum, `ProviderResult`, `FlightStatusResult`, `IFlightStatusProvider`, `IFlightStatusAggregator`, normalisation mapping tables, stub test data table.

---

## 3 – Provider Interface & Stub Implementations

**Prompt:**
> Implement `IFlightStatusProvider` with two concrete stub implementations: `AeroTrackProvider` (verbose, with terminal/gate/delay reason) and `QuickFlightProvider` (minimal, no gate/terminal). Both must be deterministic — hardcode responses for BA123, LH456, FR789, EK001, XX999. Use different status vocabularies that require normalisation.

**Accepted:** Both providers with stub data dictionaries and correct field mapping.  
**Modified:** Added `SafeGetAsync` wrapper in aggregator to catch individual provider exceptions.

---

## 4 – Status Normaliser

**Prompt:**
> Implement `IStatusNormalizer` and `StatusNormalizer` with switch expressions mapping AeroTrack vocabulary (ON_TIME, DEPARTED_LATE, ARRIVED_LATE, DELAYED, CANCELLED, DIVERTED) and QuickFlight vocabulary (ON_TIME, ONTIME, LATE, DELAYED, CANCELLED, DIVERTED) to the unified enum.

**Accepted:** Both switch expressions as written.

---

## 5 – Aggregator

**Prompt:**
> Implement `FlightStatusAggregator` that queries all providers in parallel using `Task.WhenAll`, filters null responses, picks the result with the latest `LastUpdatedUtc`, logs the query to SQL Server via EF Core, and handles the case where both providers return null (return Unknown with a message).

**Accepted:** Full implementation including parallel fan-out, LINQ ordering, and EF Core persistence.

---

## 6 – Program.cs / DI

**Prompt:**
> Write Program.cs for a .NET 9 Minimal API with: EF Core SQL Server registration, singleton `StatusNormalizer`, scoped `IFlightStatusProvider` registrations for both providers, scoped aggregator, Swagger/Swashbuckle, CORS for localhost:4200, auto-migration on startup, and a `/flights/status` endpoint with input validation (400 for missing/invalid params).

**Accepted:** Full Program.cs as written.  
**Modified:** Moved `public partial class Program {}` to the bottom for integration test accessibility.

---

## 7 – EF Core Migration

**Prompt:**
> Generate the initial EF Core migration for `FlightQueryLog` with an index on `(FlightNumber, FlightDate)`.

**Accepted:** Migration generated via `dotnet ef migrations add InitialCreate`.

---

## 8 – xUnit Tests

**Prompt:**
> Write xUnit tests covering: all AeroTrack/QuickFlight normalisation vocabulary mappings, aggregator provider-selection logic (both respond — pick newest, only one responds, neither responds), and stub provider return values.

**Accepted:** Full test suite structure.  
**Modified:** Used `Microsoft.EntityFrameworkCore.InMemory` for DbContext in aggregator tests to avoid needing a live SQL Server.

---

## 9 – Angular App

**Prompt:**
> Create an Angular 21 standalone app with: a `FlightStatusService` using `HttpClient`, a `SearchFormComponent` with flight number input and date picker, a `StatusCardComponent` showing the unified result with colour-coded status badge (green=OnTime, amber=Delayed, red=Cancelled/Diverted, grey=Unknown), AeroTrack-only fields shown conditionally, and a loading spinner and error state.

**Accepted:** Full component structure, signal-based state, computed status class/label, SCSS colour coding.

---

## 10 – README

**Prompt:**
> Write a README covering project structure, architecture diagram, prerequisites, how to run (API, Angular, tests), API reference with example response, and test flight numbers.

**Accepted:** Full README as written.
