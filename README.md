# MiniJira API

A RESTful task management Web API built with ASP.NET Core, Entity Framework Core, and PostgreSQL.

## Tech Stack
- **Framework:** .NET 10 / ASP.NET Core Web API
- **Database & ORM:** PostgreSQL 17 (Docker Compose), Entity Framework Core (Npgsql, Fluent API, Code-First Migrations)
- **Validation:** FluentValidation (`IValidator<T>`, explicit async validation)
- **Error Handling:** Global `IExceptionHandler` with RFC 7807 `ProblemDetails`
- **Logging:** Serilog (structured logging to Console and rolling daily files)
- **Documentation:** Swagger / OpenAPI (Swashbuckle)
- **Architecture:** Layered Architecture (Controller -> Service -> Repository) with DI and DTOs

## Domain Model
- **Project** 1..* **WorkItem** (required relation, `Cascade` delete)
- **User** 1..* **WorkItem** (optional assignee, `SetNull` delete, unique normalized email)

## API Endpoints

### Projects
| Method | Endpoint | Description |
| --- | --- | --- |
| `GET` | `/api/projects` | Get all projects |
| `POST` | `/api/projects` | Create a new project |

### Users
| Method | Endpoint | Description |
| --- | --- | --- |
| `GET` | `/api/users` | Get all users |
| `POST` | `/api/users` | Create a new user (409 ProblemDetails on duplicate email) |

### Tasks
| Method | Endpoint | Description |
| --- | --- | --- |
| `GET` | `/api/tasks` | Get paged and filtered tasks (`projectId`, `assigneeId`, `isDone`, `priority`, `search`, `page`, `pageSize`) |
| `GET` | `/api/tasks/active` | Get active tasks sorted by priority and creation date |
| `GET` | `/api/tasks/stats` | Get task statistics |
| `GET` | `/api/tasks/{id}` | Get a task by ID |
| `POST` | `/api/tasks` | Create a new task |
| `PATCH` | `/api/tasks/{id}/complete` | Mark a task as completed |
| `DELETE` | `/api/tasks/{id}` | Delete a task by ID |

## Getting Started

```bash
git clone https://github.com/florix-jvm/mini-jira.git
cd mini-jira
docker compose up -d
cd MiniJira.Api
dotnet run
```
Database migrations are applied automatically on startup. Logs are written to console and `MiniJira.Api/logs/` (7-day retention).
Open `http://localhost:<port>/swagger` to explore and test the API.