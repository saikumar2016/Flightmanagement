# Reflection

> _This file is to be completed after the first evaluator pass. Initial notes are added here as self-assessment._

---

## Self-Assessment Before Evaluation

### What went well

- **Provider abstraction** is clean: the endpoint references only `IFlightStatusAggregator`; neither concrete provider type appears in `Program.cs`.
- **Normalisation** is fully decoupled into `IStatusNormalizer` / `StatusNormalizer`, independently testable.
- **Parallel fan-out** with `Task.WhenAll` ensures QuickFlight's lower latency benefit is preserved while AeroTrack's richer data is used when it wins the timestamp comparison.
- **EF Core + LINQ** audit log provides operational observability without coupling it to the main response path (failures are swallowed and logged, never surfacing to the caller).
- **Angular signals** + `computed()` keep the UI reactive without manual change detection.
- **spec.md committed first** — design-before-code discipline satisfied.

### Potential gaps / things to watch

- **Integration tests** are not written; only unit tests exist. End-to-end coverage of the HTTP endpoint is missing.
- **Migration auto-apply** in `Program.cs` is a dev convenience; a production deployment should use a migration script or a dedicated migration step in CI/CD.
- **No rate limiting or authentication** — acceptable for a prototype but would be required in production.
- **Angular error handling** covers HTTP errors; it does not distinguish 400 from 500 with different UX treatment.

---

## After Evaluator Feedback

_To be filled in after receiving the evaluator report._

| Dimension | Score | Feedback | Fix applied |
|---|---|---|---|
| Analyze | — | — | — |
| Architect | — | — | — |
| Design | — | — | — |
| Develop | — | — | — |
| Test | — | — | — |
| Deploy | — | — | — |
| Operate | — | — | — |
| Document | — | — | — |

---

## What I Would Do Differently

1. **Add integration tests** using `WebApplicationFactory<Program>` to cover the full HTTP request/response cycle.
2. **Introduce a circuit-breaker** (e.g. Polly) on each provider to handle repeated failures gracefully with exponential back-off.
3. **Response caching** — a short TTL (e.g. 60 s) cache keyed on `(flightNumber, date)` would reduce redundant provider calls for the same flight.
4. **Angular unit tests** for the service and components using `HttpClientTestingModule`.
