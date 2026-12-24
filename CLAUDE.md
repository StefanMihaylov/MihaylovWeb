# Notes for Claude

## Out of scope

- `ApiDictionary/` is **on hold** and out of scope for the dependency graph, health checks and the features after them. Do not list it as missing work (no `AddHealthChecks()`, no API client, no UI module, no DG issues). Keep the code, do not delete it. See `ApiDictionary/README.md`.

## Conventions

- `Directory.Build.targets` lives at the repo root. `Common\Directory.Build.props` sets `SkipDependencyAttributes`, so the `Common.*` projects are skipped.
- The API clients (`*ApiClient.cs`) are partial classes next to NSwag-generated code in `Generated\`. Do not edit the generated files. Regenerate them after an API change.
- Health endpoints come from `HealthController` in `Mihaylov.Common.Host` (`/health/live`, `/health/ready`, `/health/dependencies`). A host needs `AddHealthChecks()` to serve them.
