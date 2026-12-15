# MiniJira API

A RESTful task management Web API built with ASP.NET Core, Entity Framework Core, and SQLite.

## Tech Stack
- **Framework:** .NET 10 / ASP.NET Core Web API
- **ORM & Database:** Entity Framework Core, SQLite (Code-First Migrations)
- **Documentation:** Swagger / OpenAPI (Swashbuckle)
- **Architecture:** Layered Architecture (Controller -> Service -> Repository) with Dependency Injection

## API Endpoints

| Method | Endpoint | Description |
| --- | --- | --- |
| `GET` | `/api/tasks` | Get all tasks |
| `GET` | `/api/tasks/active` | Get active tasks sorted by priority and creation date |
| `GET` | `/api/tasks/stats` | Get task statistics (total, done, active, high-priority active) |
| `GET` | `/api/tasks/{id}` | Get a task by ID |
| `POST` | `/api/tasks` | Create a new task |
| `PATCH` | `/api/tasks/{id}/complete` | Mark a task as completed |
| `DELETE` | `/api/tasks/{id}` | Delete a task by ID |

## Getting Started

```bash
git clone [https://github.com/Florix-jvm/mini-jira.git](https://github.com/Florix-jvm/mini-jira.git)
cd mini-jira/MiniJira.Api
dotnet run

Database migrations are applied automatically on startup. Open http://localhost:<port>/swagger to explore and test the API.