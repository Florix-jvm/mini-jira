# MiniJira API

A RESTful task management Web API built with ASP.NET Core, Entity Framework Core, and PostgreSQL.

## Tech Stack
- **Framework:** .NET 10 / ASP.NET Core Web API
- **Database & ORM:** PostgreSQL 17 (Docker Compose), Entity Framework Core (Npgsql, Fluent API, Code-First Migrations)
- **Documentation:** Swagger / OpenAPI (Swashbuckle)
- **Architecture:** Layered Architecture (Controller -> Service -> Repository) with Dependency Injection and DTOs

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
| `POST` | `/api/users` | Create a new user (409 on duplicate email) |

### Tasks
| Method | Endpoint | Description |
| --- | --- | --- |
| `GET` | `/api/tasks` | Get all tasks with project and assignee info |
| `GET` | `/api/tasks/active` | Get active tasks sorted by priority and creation date |
| `GET` | `/api/tasks/stats` | Get task statistics |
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