"# TaskBoard Project" 
# TaskBoard API

A RESTful API built with ASP.NET Core for managing tasks, sprints, and team collaboration — inspired by Jira-style board workflows.

---

## Tech Stack

- **Framework** — ASP.NET Core Web API (.NET 8)
- **ORM** — Entity Framework Core
- **Database** — SQLite
- **Authentication** — JWT Bearer Tokens
- **Architecture** — Repository Pattern + Service Layer

---

## Project Structure
```
TaskBoard/
├── Controllers/       # API endpoints
├── Helper/
│   └── Filters/       # Global exception filter
├── Interface/         # Service & repository contracts
├── Models/
│   ├── Model/         # EF Core entity models
│   ├── DTO/           # Data transfer objects
│   └── Schemas/       # Request/response schemas
├── Repository/        # Service implementations
├── appsettings.json   # Configuration
└── Program.cs         # App bootstrap & middleware
```

---

## Setup Instructions

### 1. Clone the repository
```bash
git clone https://github.com/your-username/taskboard.git
cd taskboard
```

### 2. Configure `appsettings.json`
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=taskboard.db"
  },
  "JwtSettings": {
    "SecretKey": "your-secret-key-min-32-characters",
    "Issuer": "TaskBoardAPI",
    "Audience": "TaskBoardClient",
    "ExpiryInMinutes": 60
  }
}
```

### 3. Apply migrations
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 4. Run the API
```bash
dotnet run
```

API will be available at `https://localhost:7213`

---

## API Reference

### Auth

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | `/api/Auth/Register` | Register a new user | ❌ |
| POST | `/api/Auth/Login` | Login and receive JWT token | ❌ |

**Login response:**
```json
{
  "isSuccess": true,
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5c..."
  }
}
```

---

### Tasks

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/api/TaskBoard/GetAllTask` | Get all active tasks with user & status | ✅ |
| POST | `/api/TaskBoard/CreateTask` | Create a new task | ✅ |
| PUT | `/api/TaskBoard/UpdateTask/{id}` | Update an existing task | ✅ |
| DELETE | `/api/TaskBoard/DeleteTask/{id}` | Soft delete (sets status to DEL) | ✅ |

**Task response shape:**
```json
{
  "isSuccess": true,
  "data": [
    {
      "id": 1,
      "title": "Design system audit",
      "description": "...",
      "status": "In Progress",
      "assignedTo": "Sree Karan H",
      "originalHours": 8,
      "remainingHours": 4,
      "completedHours": 4,
      "discussion": "...",
      "createdOn": "2025-01-01T00:00:00"
    }
  ]
}
```

---

### Authenticated Requests

All protected endpoints require a Bearer token in the Authorization header:
```http
GET /api/TaskBoard/GetAllTask
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5c...
```

---

## Database Schema
```sql
Users       → Id, Name, Email, PasswordHash, StripeCustomerId, CreatedOn, ModifiedOn
Tasks       → Id, Title, Description, StatusId (FK), UserId (FK),
              OriginalHours, RemainingHours, CompletedHours, Discussion, CreatedOn
TaskStatus  → Id, Name, Code
ErrorLogs   → Id, Message, StackTrace, Source, UserId, CreatedOn
```

---

## Design Decisions

### 1. JWT with Custom Claims
`ClaimTypes.*` was avoided in favour of plain string keys (`userId`, `emailaddress`, `name`) to produce clean, readable JWT payloads without the verbose XML schema URIs. `MapInboundClaims = false` is set to prevent ASP.NET Core from remapping them on the way in.

### 2. Global Exception Filter
A centralised `ExceptionFilter` (`IAsyncExceptionFilter`) handles all unhandled exceptions across every controller. It automatically logs the error (message, stack trace, source, userId) to the `ErrorLogs` table and returns a consistent `500` response — eliminating the need for try/catch in every service method.

### 3. Repository + Service Pattern
Business logic lives in the `Repository/` layer behind interfaces defined in `Interface/`. Controllers stay thin — they only handle HTTP concerns (request parsing, response shaping) and delegate everything else to the service layer. This makes unit testing and swapping implementations straightforward.

### 4. DTO Projection
Queries use `.Select(t => new TaskDto { ... })` rather than returning raw EF entities. This avoids over-fetching, prevents circular reference issues during JSON serialisation, and gives explicit control over what the API surface exposes.

### 5. Soft Delete
Tasks are never hard-deleted. A `StatusId` pointing to a `TaskStatus` with `Code = "DEL"` acts as a soft delete flag. All queries filter with `.Where(t => t.TaskStatus.Code != "DEL")`, preserving history and enabling future restore/audit features.

### 6. CORS
CORS is configured with explicit origin whitelisting (`WithOrigins(...)`) for production. `AllowAnyOrigin` is only used during local development. The CORS middleware is registered before `UseAuthentication` and `UseAuthorization` to ensure preflight requests are handled correctly.

---

## Error Response Shape

All errors — whether validation failures or unhandled exceptions — return a consistent structure:
```json
{
  "isSuccess": false,
  "data": null,
  "message": "Descriptive error message",
  "statusCode": 500
}
```

---

## License

MIT