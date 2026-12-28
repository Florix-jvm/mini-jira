# MiniJira API

A production-style RESTful task management Web API built with **.NET 10**, **ASP.NET Core**, **Entity Framework Core**, **PostgreSQL**, **JWT Auth**, **xUnit**, and **Docker Compose**.

## Features & Tech Stack
- **Framework:** .NET 10 / ASP.NET Core Web API
- **Database & ORM:** PostgreSQL 17, Entity Framework Core (Npgsql, Fluent API, Code-First Migrations, `EF.Functions.ILike`)
- **Security & Auth:** JWT Bearer (HS256), PBKDF2 password hashing (`PasswordHasher`), RBAC (`User`/`Admin`) + resource-based authorization via `Claims`
- **Validation & Error Handling:** FluentValidation (`IValidator<T>`, explicit async validation) + Global `IExceptionHandler` with RFC 7807 `ProblemDetails`
- **Observability:** Serilog structured logging (Console + rolling daily files) and `/health` check endpoint
- **Testing:** 23 automated tests — Unit tests (`xUnit` + `NSubstitute`) and End-to-End Integration tests (`WebApplicationFactory` with isolated temporary PostgreSQL databases)
- **Containerization:** Multi-stage `Dockerfile` (non-root `$APP_UID`) and `docker-compose.yml` with `pg_isready` healthcheck
- **Architecture:** Layered Architecture (Controller -> Service -> Repository) with DI, DTOs, and `IOptions<T>` (`ValidateOnStart`)

## Quick Start (Docker Compose)

Run the entire stack (`MiniJira.Api` + `PostgreSQL 17`) with one command:

```bash
git clone [https://github.com/YOUR_USERNAME/mini-jira.git](https://github.com/YOUR_USERNAME/mini-jira.git)
cd mini-jira
docker compose up -d --build
```

Database migrations are applied automatically on startup.
- **Health Check:** `http://localhost:8080/health`
- **Swagger UI:** `http://localhost:8080/swagger` (use the **Authorize** button with a JWT token)

## Running Locally (Development)

```bash
docker compose up -d postgres
cd MiniJira.Api
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "YOUR_STRONG_SECRET_KEY_AT_LEAST_32_CHARS"
dotnet run
```

## Running Tests

Make sure the `postgres` container is running (integration tests create and drop an isolated temporary `minijira_test_*` database automatically):

```bash
docker compose up -d postgres
dotnet test
```

## API Endpoints

### System & Auth
| Method | Endpoint | Access | Description |
| --- | --- | --- | --- |
| `GET` | `/health` | Public | Service health check |
| `POST` | `/api/auth/register` | Public | Register a new user (`User` role) and issue JWT |
| `POST` | `/api/auth/login` | Public | Authenticate user and issue JWT |
| `GET` | `/api/auth/me` | Authenticated | Get current user info from JWT claims |

### Projects & Users
| Method | Endpoint | Access | Description |
| --- | --- | --- | --- |
| `GET` | `/api/projects` | Authenticated | Get all projects |
| `POST` | `/api/projects` | Admin | Create a new project |
| `GET` | `/api/users` | Admin | Get all users (without `PasswordHash`) |

### Tasks
| Method | Endpoint | Access | Description |
| --- | --- | --- | --- |
| `GET` | `/api/tasks` | Authenticated | Get paged and filtered tasks (`projectId`, `assigneeId`, `isDone`, `priority`, `search`, `page`, `pageSize`) |
| `GET` | `/api/tasks/active` | Authenticated | Get active tasks sorted by priority and creation date |
| `GET` | `/api/tasks/stats` | Authenticated | Get task statistics |
| `GET` | `/api/tasks/{id}` | Authenticated | Get a task by ID |
| `POST` | `/api/tasks` | Authenticated | Create a new task |
| `PATCH` | `/api/tasks/{id}/complete` | Assignee or Admin | Mark a task as completed |
| `DELETE` | `/api/tasks/{id}` | Admin | Delete a task by ID |