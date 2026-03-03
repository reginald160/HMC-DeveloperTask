# HMCTS DTS Developer Challenge – Task Manager

A simple tasks system for caseworkers.

- Backend: **ASP.NET Core 8 Web API**, **EF Core**, **SQL Server**, **Swagger**
- Frontend: **React (Vite)**
- Tests: **NUnit** (+ Moq, FluentAssertions, EF InMemory)

## Features

### Backend API
- Create a task (title, optional description, status, due date/time)
- Retrieve a task by ID
- Retrieve all tasks
- Update a task
- Update task status
- Delete a task

### Frontend
- Create, view, edit, delete tasks
- Inline status updates

## Quick start (Docker)

Prereqs: Docker Desktop

```bash
docker compose up --build
```

- API: `http://localhost:5001/swagger`
- UI: `http://localhost:8080`

## Quick start (local dev)

### Backend
Prereqs: .NET SDK 8, SQL Server (or Docker SQL Server)

1) Start SQL Server (Docker example)

```bash
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=Your_password123" -p 1433:1433 --name hmcts-sql -d mcr.microsoft.com/mssql/server:2022-latest
```

2) Run the API

```bash
cd backend/src/TaskManager.Api
# Ensure the connection string in appsettings.json matches your SQL Server

dotnet restore

dotnet run
```

Swagger:
- `http://localhost:5001/swagger`

Migrations:
- The app runs `db.Database.Migrate()` on startup.
- An initial migration is included in `Migrations/`.

### Frontend
Prereqs: Node 20+

```bash
cd frontend
npm install
npm run dev
```

By default it calls the API at `http://localhost:5001`.

To override:

```bash
# Linux/macOS
export VITE_API_BASE_URL=http://localhost:5001
npm run dev

# Windows PowerShell
$env:VITE_API_BASE_URL="http://localhost:5001"
npm run dev
```

## API endpoints

Base path: `/api`

| Method | Path | Description |
|---|---|---|
| POST | `/tasks` | Create task |
| GET | `/tasks` | Get all tasks |
| GET | `/tasks/{id}` | Get task by id |
| PUT | `/tasks/{id}` | Full update |
| PATCH | `/tasks/{id}/status` | Update status |
| DELETE | `/tasks/{id}` | Delete |

Full request/response examples are available in Swagger.

## Tests + coverage

```bash
cd backend

dotnet test \
  /p:CollectCoverage=true \
  /p:CoverletOutputFormat=cobertura \
  /p:CoverletOutput=./TestResults/coverage/
```

This produces Cobertura coverage output under `backend/TestResults/coverage/`.

## Notes

- `DueAtUtc` is treated as **UTC** at the API boundary.
- Error responses follow `application/problem+json` (ProblemDetails / ValidationProblemDetails).
- CORS is configured for `http://localhost:5173` and `http://localhost:8080`.
