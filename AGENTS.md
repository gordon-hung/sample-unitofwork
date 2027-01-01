# AGENTS.md

Instructions for AI coding agents (Codex, Claude Code, GitHub Copilot, Cursor and similar tools) working in **sample-unitofwork**.

## Read the README first

Before changing anything, read the project documentation:

- [README.md](README.md) - English
- [README.zh-TW.md](README.zh-TW.md) - Traditional Chinese (繁體中文)

The README explains what this sample demonstrates, how it is organised and how to run it. Treat it as the source of truth for the intent of the project.

**Keep both README files in sync.** When a change affects behaviour, configuration, setup steps or project structure described in the README, update `README.md` and `README.zh-TW.md` in the same change.

## Repository facts

- GitHub: `gordon-hung/sample-unitofwork`
- Solution: `SampleUnitOfWork.sln`
- Target framework: .NET 11 (`net11.0`), defined once in `Directory.Build.props` together with `ImplicitUsings` and `Nullable`. Do not add `<TargetFramework>` to individual project files.
- Root namespace: `SampleUnitOfWork.*`. Keep namespaces aligned with project and folder names.
- Projects:
  - `src/SampleUnitOfWork.Repositories/SampleUnitOfWork.Repositories.csproj` (library/app)
  - `src/SampleUnitOfWork.Services/SampleUnitOfWork.Services.csproj` (library/app)
  - `src/SampleUnitOfWork.WebApi/SampleUnitOfWork.WebApi.csproj` (web)
  - `src/SampleUnitOfWork/SampleUnitOfWork.csproj` (library/app)
  - `tests/SampleUnitOfWork.RepositoryTests/SampleUnitOfWork.RepositoryTests.csproj` (tests)
  - `tests/SampleUnitOfWork.ServiceTests/SampleUnitOfWork.ServiceTests.csproj` (tests)
  - `tests/SampleUnitOfWork.WebApiTests/SampleUnitOfWork.WebApiTests.csproj` (tests)
  - `tests/SampleUnitOfWorkTests/SampleUnitOfWorkTests.csproj` (tests)

## Build and test

```bash
dotnet restore
dotnet build
dotnet test
```

CI runs on GitHub Actions: `.github/workflows/codecov.yml`, `.github/workflows/dotnet.yml`, `.github/workflows/osv-scanner.yml`, `.github/workflows/sonarcloud.yml`. The OSV-Scanner workflow generates `packages.lock.json` during the run so that transitive packages are scanned; do not commit that file. Keep the `dotnet-version` in every workflow in line with the target framework.

## Conventions

- Follow the existing code style and `.editorconfig` (when present). Match the surrounding code before introducing new patterns.
- Async methods end with `Async`; interfaces start with `I`; prefer constructor injection.
- Tests use xUnit + NSubstitute. Do not introduce other test or mocking frameworks (NUnit, MSTest, Moq, FakeItEasy). Add or update tests together with behaviour changes.
- Tests must never contact a real service. `tests/Shared/SqliteTodoDatabase.cs` replaces MySQL with an in-memory SQLite database, so keep the SQL in repositories valid for both. Keep coverage at 80% or higher.
- Values in `appsettings*.json` are local development samples. Never commit real secrets, tokens or connection strings.
- Commit messages follow Conventional Commits (`feat:`, `fix:`, `refactor:`, `docs:`, `chore:`, `ci:`).
