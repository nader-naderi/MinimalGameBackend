# Minimal Game Backend — .NET game-services prototype

A layered backend experiment for user and player data in a game client, written in C# and ASP.NET Core. The repository is a development snapshot, not a claim of a live or commercially shipped service.

## Architecture
- [MinimalGameAPI](MinimalGameAPI): API controllers and startup composition, Swagger and authentication configuration.
- [DataAccessLayer](DataAccessLayer): EF Core SQL Server contexts, repository interfaces and migrations.
- [ServiceLayer](ServiceLayer): service contracts.
- [DataTransferObjects](DataTransferObjects), [MinimalGameDataLibrary](MinimalGameDataLibrary) and [OperationResults](OperationResults): transport models, persistent models and response abstractions.
- [Tests](Tests): controller/service/repository test project with NUnit, Moq, and some incomplete fixtures.

## Reproduce / inspect
The API targets .NET 7. Configure an isolated database and local secrets before running; do not reuse historical credentials or data. Start with `dotnet build MinimalGameAPI/MinimalGameAPI.csproj` and `dotnet test Tests/MinimalGameAPI.UnitTests.csproj`. Inspect the solution `TestGameBackend.sln` for all linked projects. Tests are present but were not executed as part of this documentation review; client synchronization, runtime and deployment are unverified.

**Engineering value:** dependency boundaries, persistence and DTO separation, API contracts and test scaffolding.

## Engineering hardening branch

This branch corrects false-success player read/update responses, prevents repository errors being returned as successful lists, fixes the single-player delete route and restricts both deletion endpoints to the administrator role. Public signup explicitly assigns the User role and handles exceptions without exposing internal details. These changes do not constitute a complete auth or ownership review: player-level access isolation and the user-to-player lookup remain unfinished, and this prototype must not be exposed as a production service.

The original target is .NET 7 (historical, out of support); the test workflow pins the original-generation SDK 7.0.410 solely to reproduce existing code. Never use historical credentials. Current CI builds and runs tests against mocks; it does not connect to SQL Server, launch the API or deploy. For focused regression checks:

```sh
dotnet test Tests/MinimalGameAPI.UnitTests.csproj --filter FullyQualifiedName~PortfolioRegressionTests
```

Tests exercise missing player reads and updates, repository failure handling, route/role metadata, registration role assignment and null-inner-exception handling. See CI results for actual outcomes. Production suitability, SQL Server integration and client synchronization are not verified.
