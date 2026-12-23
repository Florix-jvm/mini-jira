# MiniJira API

A RESTful task management Web API built with .NET 10, ASP.NET Core, Entity Framework Core, and PostgreSQL.

## Tech Stack
- **Framework:** .NET 10 / ASP.NET Core Web API
- **Database & ORM:** PostgreSQL 17 (Docker Compose), Entity Framework Core (Npgsql, Fluent API, Code-First Migrations)
- **Security & Auth:** JWT Bearer (HS256), PBKDF2 password hashing (`PasswordHasher`), RBAC (`User`/`Admin`) + resource-based authorization via `Claims`
- **Validation:** FluentValidation (`IValidator<T>`, explicit async validation)
- **Error Handling:** Global `IExceptionHandler` with RFC 7807 `ProblemDetails`
- **Logging:** Serilog (structured logging to Console and rolling daily files)
- **Documentation:** Swagger / OpenAPI (Swashbuckle with Bearer authentication)
- **Architecture:** Layered Architecture (Controller -> Service -> Repository) with DI and DTOs

## API Endpoints

### Auth
| Method | Endpoint | Access | Description |
| --- | --- | --- | --- |
| `POST` | `/api/auth/register` | Public | Register a new user (`User` role) and issue JWT |
| `POST` | `/api/auth/login` | Public | Authenticate user and issue JWT |
| `GET` | `/api/auth/me` | Authenticated | Get current user info from JWT claims |

### Projects
| Method | Endpoint | Access | Description |
| --- | --- | --- | --- |
| `GET` | `/api/projects` | Authenticated | Get all projects |
| `POST` | `/api/projects` | Admin | Create a new project |

### Users
| Method | Endpoint | Access | Description |
| --- | --- | --- | --- |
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

## Getting Started

```bash
git clone [https://github.com/Florix-jvm/mini-jira.git](https://github.com/Florix-jvm/mini-jira.git)
cd mini-jira
docker compose up -d
cd MiniJira.Api
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "YOUR_STRONG_SECRET_KEY_AT_LEAST_32_CHARS"
dotnet run
```

Database migrations are applied automatically on startup. Open `http://localhost:<port>/swagger` and use the **Authorize** button with a JWT token.