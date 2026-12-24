# ApiDictionary: ON HOLD

**Status:** on hold / abandoned for now (noted December 2026).

This project is **out of scope** for the dependency graph feature, the health check feature and the features planned after them. It is kept in the repository on purpose because it contains initial implementations that are not worth deleting. Please do not remove it.

## What is here

| Project | Purpose |
|---|---|
| `Mihaylov.Api.Dictionary` | The API host (`Program.cs`, `Dockerfile`) |
| `Mihaylov.Api.Dictionary.Contracts` | Contracts |
| `Mihaylov.Api.Dictionary.DAL` | Data access layer |
| `Mihaylov.Api.Dictionary.Data` | Data and services |
| `Mihaylov.Api.Dictionary.Database` | `DictionaryDbContext` and migrations |

## What it means for other work

- **Dependency graph:** do not track or fix issues for this project.
- **Health checks:** it does not need `AddHealthChecks()`, a database check or a probe until it is resumed.
- **Web:** it has no API client and no UI module, so Web does not call it.
- **Solutions:** it is not part of `MihaylovWeb.slnx`, so a normal build of that solution does not compile it. The repo-root `Directory.Build.targets` still applies if you build it separately.

## If it is resumed

1. Add it to a solution and make sure it builds with the current `Common.*` packages.
2. Add `AddHealthChecks()` with a `DictionaryDbContext` check tagged `ready` (see the health check pattern in `Mihaylov.Api.Other`).
3. Add an API client, regenerate it from the Swagger, and add a UI module in Web if it should appear there.
4. Review the dependency graph issues that apply to hosts (module info, dependencies endpoint, authorization).
