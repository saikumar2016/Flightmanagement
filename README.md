# Flight Status – README

## Overview

SkyRoute Flight Status is a full-stack web application that lets support agents look up the real-time status of any flight by entering a flight number and date. The system queries two flight data providers (AeroTrack and QuickFlight), normalises their responses into a single unified status model, and displays the result with colour coding.

---

## Architecture

```
flight-status-ui (Angular 21)
        │  HTTP GET /flights/status?flightNumber=&date=
        ▼
FlightStatus.Api (.NET 9 Minimal API)
        │
        ├── IFlightStatusAggregator
        │       └── FlightStatusAggregator
        │               ├── AeroTrackProvider  (IFlightStatusProvider)
        │               └── QuickFlightProvider (IFlightStatusProvider)
        │
        ├── IStatusNormalizer → StatusNormalizer
        │
        └── FlightStatusDbContext (EF Core → SQL Server)
                └── FlightQueryLogs (audit table)
```

### Key design decisions

| Decision | Rationale |
|---|---|
| .NET 9 Minimal API | Lightweight, no controller ceremony, cleaner DI registration |
| `IFlightStatusProvider` interface | Endpoint only depends on `IFlightStatusAggregator`; providers are fully swappable via DI |
| Parallel provider calls | Both providers are queried concurrently; individual failures don't block the other |
| Status normaliser (separate service) | Keeps mapping logic independently testable, decoupled from providers |
| EF Core + SQL Server | Audit log for every query; LINQ used for all data access |
| Angular 21 standalone signals | Modern reactive pattern without NgModules overhead |

---

## Project Structure

```
submissions/Developer/UseCase/
├── README.md
├── spec.md                    # Data model & interface definitions (written first)
├── prompts.md                 # All Copilot prompts used
├── reflection.md              # Evaluator feedback & retrospective
├── FlightStatus.Api/          # .NET 9 Minimal API
│   ├── Program.cs
│   ├── Models/                # UnifiedFlightStatus, ProviderResult, FlightStatusResult
│   ├── Providers/
│   │   ├── IFlightStatusProvider.cs
│   │   ├── AeroTrack/         # AeroTrackProvider + AeroTrackResponse
│   │   └── QuickFlight/       # QuickFlightProvider + QuickFlightResponse
│   ├── Services/
│   │   ├── IStatusNormalizer / StatusNormalizer
│   │   ├── IFlightStatusAggregator / FlightStatusAggregator
│   └── Data/
│       ├── FlightStatusDbContext.cs
│       ├── Entities/FlightQueryLog.cs
│       └── Migrations/
├── FlightStatus.Tests/        # xUnit tests
│   ├── StatusNormalizerTests.cs
│   ├── FlightStatusAggregatorTests.cs
│   ├── AeroTrackProviderTests.cs
│   └── QuickFlightProviderTests.cs
└── flight-status-ui/          # Angular 21 standalone app
    └── src/app/
        ├── models/flight-status.model.ts
        ├── services/flight-status.service.ts
        └── components/
            ├── search-form/
            └── status-card/
```

---

## Prerequisites

| Tool | Minimum version |
|---|---|
| .NET SDK | 9.0 |
| SQL Server / LocalDB | SQL Server 2019+ or LocalDB |
| Node.js | 18+ |
| Angular CLI | 21+ (`npm install -g @angular/cli`) |

---

## How to Run

### 1. Database

The API auto-applies EF Core migrations on startup using LocalDB by default.

To use a different SQL Server, update `ConnectionStrings:FlightStatusDb` in `FlightStatus.Api/appsettings.json`:

```json
"ConnectionStrings": {
  "FlightStatusDb": "Server=YOUR_SERVER;Database=FlightStatusDb;Trusted_Connection=True;"
}
```

To apply migrations manually:

```bash
cd FlightStatus.Api
dotnet ef database update
```

### 2. Backend API

```bash
cd FlightStatus.Api
dotnet run
```

The API starts on **http://localhost:5000** (Swagger UI at http://localhost:5000/swagger).

### 3. Frontend

```bash
cd flight-status-ui
npm install        # first time only
ng serve
```

Open **http://localhost:4200** in your browser.

### 4. Running tests

```bash
cd FlightStatus.Tests
dotnet test
```

---

## API Reference

### GET /flights/status

| Parameter | Type | Required | Description |
|---|---|---|---|
| `flightNumber` | string | Yes | IATA flight code, e.g. `BA123` |
| `date` | string | Yes | Date in `yyyy-MM-dd` format |

**200 OK** – returns `FlightStatusResult` JSON  
**400 Bad Request** – missing or invalid parameters

#### Example

```
GET /flights/status?flightNumber=BA123&date=2026-06-29
```

```json
{
  "flightNumber": "BA123",
  "date": "2026-06-29",
  "status": "Delayed",
  "scheduledDeparture": "2026-06-29T10:00:00Z",
  "actualDeparture": "2026-06-29T10:45:00Z",
  "scheduledArrival": "2026-06-29T14:00:00Z",
  "actualArrival": "2026-06-29T14:50:00Z",
  "terminal": "T2",
  "gate": "G14",
  "delayReason": "Late inbound aircraft",
  "lastUpdatedUtc": "2026-06-29T11:00:00Z",
  "providerName": "AeroTrack",
  "message": null
}
```

---

## Test Flight Numbers (Stub Data)

| Flight | AeroTrack | QuickFlight | Expected result |
|---|---|---|---|
| `BA123` | Delayed (updated 11:00) | OnTime (updated 10:55) | **Delayed** (AeroTrack wins – newer) |
| `LH456` | OnTime (updated 07:10) | OnTime (updated 07:05) | **OnTime** (AeroTrack wins – newer) |
| `FR789` | Cancelled (updated 06:00) | No data | **Cancelled** (only AeroTrack) |
| `EK001` | No data | Diverted (updated 13:30) | **Diverted** (only QuickFlight) |
| `XX999` | No data | No data | **Unknown** |

---

## Assumptions

See [spec.md](spec.md) for the full list of assumptions documented before implementation.

---

## GitHub Copilot Usage

This project was built with active GitHub Copilot assistance. See [prompts.md](prompts.md) for a complete log of prompts used and [reflection.md](reflection.md) for retrospective notes.
