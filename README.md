# sample-unitofwork

[![Build & Test](https://github.com/gordon-hung/sample-unitofwork/actions/workflows/build.yml/badge.svg)](https://github.com/gordon-hung/sample-unitofwork/actions/workflows/build.yml) [![Ask DeepWiki](https://img.shields.io/badge/Ask-DeepWiki-blue)](https://deepwiki.com/gordon-hung/sample-unitofwork) [![codecov](https://codecov.io/gh/gordon-hung/sample-unitofwork/graph/badge.svg)](https://codecov.io/gh/gordon-hung/sample-unitofwork) [![Quality gate status](https://sonarcloud.io/api/project_badges/measure?project=gordon-hung_sample-unitofwork&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=gordon-hung_sample-unitofwork) [![OSV-Scanner](https://github.com/gordon-hung/sample-unitofwork/actions/workflows/osv-scanner.yml/badge.svg)](https://github.com/gordon-hung/sample-unitofwork/actions/workflows/osv-scanner.yml)

**English** | [繁體中文](README.zh-TW.md)

A Web API that implements the **Unit of Work** pattern on top of the Repository pattern with **Dapper** and **MySQL**. The `Todos` sample includes an update that is rolled back to show how one unit of work commits or rolls back several operations together.

Unit of Work is closely related to an effective implementation of the Repository pattern, so a short introduction to repositories comes first.

## The Repository pattern

A repository is a class defined for an entity that contains all operations possible on that entity. For example, a repository for a `Customer` entity has the basic CRUD operations and any other operations related to customers. It can be implemented in two ways:

* **One repository per entity (non-generic)** - each entity has its own repository class; `Order` and `Customer` each get one.
* **Generic repository** - one repository that can be used for any entity, such as `Order`, `Customer` or others.

## Unit of Work in the Repository pattern

A unit of work is a single transaction that covers multiple insert, update and delete operations. In simple words: for a specific user action (say, registering on a website), all the inserts, updates and deletes are done in one transaction instead of several separate database transactions.

## Project structure

| Project | Responsibility |
|---|---|
| `SampleUnitOfWork` | `IUnitOfWork` / `UnitOfWork`, `IMySqlConnectionFactory`, connection options |
| `SampleUnitOfWork.Repositories` | `ITodoRepository` / `TodoRepository` (Dapper) |
| `SampleUnitOfWork.Services` | One service per use case: add, get by id, query, update, update with rollback |
| `SampleUnitOfWork.WebApi` | `TodosController`, `Program.cs` |
| `tests/*` | Unit of work, repository, service and Web API tests; they use an in-memory SQLite database, so MySQL is not needed |

## Endpoints

| Method | Path | Description |
|---|---|---|
| `POST` | `/api/Todos/Add` | Add a todo |
| `GET` | `/api/Todos/{id}` | Get a todo; `404` when the todo does not exist |
| `PATCH` | `/api/Todos/{id}` | Update a todo in a committed unit of work; `404` when the todo does not exist |
| `PATCH` | `/api/Todos/{id}/Rollback` | Update and then roll back the unit of work; `404` when the todo does not exist |

## Getting started

Prerequisites: [.NET 11 SDK](https://dotnet.microsoft.com/download) and MySQL (connection settings in `appsettings.json`).

```bash
dotnet build
dotnet test
dotnet run --project src/SampleUnitOfWork.WebApi
```

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
