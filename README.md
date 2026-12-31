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
