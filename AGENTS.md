# AGENTS.md

Instructions for AI coding agents (Codex, Claude Code, GitHub Copilot, Cursor and similar tools) working in **ghlearning-aspire-mysql-sample**.

## Read the README first

Before changing anything, read the project documentation:

- [README.md](README.md) - English
- [README.zh-TW.md](README.zh-TW.md) - Traditional Chinese (繁體中文)

The README explains what this sample demonstrates, how it is organised and how to run it. Treat it as the source of truth for the intent of the project.

**Keep both README files in sync.** When a change affects behaviour, configuration, setup steps or project structure described in the README, update `README.md` and `README.zh-TW.md` in the same change.

## Repository facts

- GitHub: `gordon-hung/ghlearning-aspire-mysql-sample`
- Solution: `Aspire.MySQLSample.sln`
- Target framework: .NET 11 (`net11.0`), defined once in `Directory.Build.props` together with `ImplicitUsings` and `Nullable`. Do not add `<TargetFramework>` to individual project files.
- Projects:
  - `Aspire.MySQLSample.AppDataMigration/Aspire.MySQLSample.AppDataMigration.csproj` (web)
  - `Aspire.MySQLSample.AppDataSeeding/Aspire.MySQLSample.AppDataSeeding.csproj` (web)
  - `Aspire.MySQLSample.AppHost/Aspire.MySQLSample.AppHost.csproj` (Aspire app host)
  - `Aspire.MySQLSample.AppRESTful/Aspire.MySQLSample.AppRESTful.csproj` (web)
  - `Aspire.MySQLSample.Core.UnitTest/Aspire.MySQLSample.Core.UnitTest.csproj` (tests)
  - `Aspire.MySQLSample.Core/Aspire.MySQLSample.Core.csproj` (library)
  - `Aspire.MySQLSample.IntegrationTest/Aspire.MySQLSample.IntegrationTest.csproj` (tests)
  - `Aspire.MySQLSample.MigrationEntry/Aspire.MySQLSample.MigrationEntry.csproj` (library)
  - `Aspire.MySQLSample.Repositories.UnitTest/Aspire.MySQLSample.Repositories.UnitTest.csproj` (tests)
  - `Aspire.MySQLSample.AppData.UnitTest/Aspire.MySQLSample.AppData.UnitTest.csproj` (tests)
  - `Aspire.MySQLSample.Repositories/Aspire.MySQLSample.Repositories.csproj` (library)
  - `Aspire.MySQLSample.ServiceDefaults/Aspire.MySQLSample.ServiceDefaults.csproj` (library)

## Build and test

```bash
dotnet restore
dotnet build
dotnet test
```

Tests must stay isolated: never connect to a real MySQL server, OpenTelemetry collector or any other external service. Replace clients with substitutes or in-memory implementations, and start the app through `IsolatedAppFactory`. Keep line coverage at 80% or above, and make sure `dotnet build` succeeds without new warnings.

CI runs on GitHub Actions: `.github/workflows/codecov.yml`, `.github/workflows/dotnet.yml`. Keep the `dotnet-version` in every workflow in line with the target framework.

## Conventions

- Follow the existing code style and `.editorconfig`. Match the surrounding code before introducing new patterns.
- Async methods end with `Async`; interfaces start with `I`; prefer constructor or `[FromServices]` injection.
- Tests use xUnit + NSubstitute. Do not introduce other test or mocking frameworks (NUnit, MSTest, Moq, FakeItEasy). Add or update tests together with behaviour changes. Unit tests must not need external services (databases, brokers, the Internet).
- Values in `appsettings*.json` are local development samples. Never commit real secrets, tokens or connection strings.
- Commit messages follow Conventional Commits (`feat:`, `fix:`, `refactor:`, `docs:`, `chore:`, `ci:`).

## Project notes

- The Aspire app host uses `Microsoft.NET.Sdk` with the `Aspire.Hosting.AppHost` and `Aspire.Hosting.Dotnet` packages (Aspire 17). Add services with `AddDotnetProject("name", "../Project/Project.csproj")`; do not use the obsolete `Aspire.AppHost.Sdk` or `AddProject<Projects.X>()`. No `dotnet workload install aspire` is needed.
- Keep the startup order in the app host: `WaitFor(mysqldb)` + `WithHttpHealthCheck("/health")` on migration, `WaitFor(migration)` on seeding, `WaitFor(seeding)` on RESTful. Without it seeding races the migration and fails with `Table 'mysqldb.users' doesn't exist`.
- MediatR stays on 12.5.0, the last Apache-2.0 release. Do not upgrade to 13+ (commercial licence).
- Unit tests must not need a running database or container; fake client interfaces with NSubstitute.
- Handlers and repository implementations are `internal`; test projects see them through `InternalsVisibleTo` (plus `DynamicProxyGenAssembly2` for NSubstitute).
- Keep the EF Core packages on the latest 9.0.x: Pomelo.EntityFrameworkCore.MySql 9.0.0 (required by Aspire.Pomelo.EntityFrameworkCore.MySql 17) supports EF Core `[9.0.0, 9.0.999]` only. `Microsoft.EntityFrameworkCore.Relational` and `MySqlConnector` are referenced explicitly in MigrationEntry to avoid version conflicts and a vulnerable transitive MySqlConnector.
- `Aspire.MySQLSample.IntegrationTest` runs the API in-process with `WebApplicationFactory<Program>` and replaces `IMediator`; it must not need a MySQL server.
