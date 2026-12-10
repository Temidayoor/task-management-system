# Employee Task Management System

An internal tool for employees to manage daily tasks, track deadlines across time zones, and view completion metrics. ASP.NET Core 10 Web API backend (EF Core Code First, SQL Server, JWT auth with refresh rotation) and a NextJS 16 (App Router, TypeScript strict) frontend.

## Setup & Run Instructions

### Prerequisites

- .NET SDK 10
- Node.js 20+
- SQL Server LocalDB (or any SQL Server instance)

### Backend

```bash
cd backend
cp src/TaskManagement.Api/appsettings.example.json src/TaskManagement.Api/appsettings.json
# edit appsettings.json: set ConnectionStrings:DefaultConnection and Jwt:SigningKey (32+ random chars) for your machine

dotnet restore
dotnet ef database update --project src/TaskManagement.Infrastructure --startup-project src/TaskManagement.Api
dotnet run --project src/TaskManagement.Api --launch-profile https
```

The API does not auto-migrate or seed data on startup; `dotnet ef database update` is the only step that creates/updates the schema, so it must be run once per connection string before `dotnet run`. The database starts empty — register a user via `POST /api/auth/register` and create tasks via `POST /api/tasks` (Swagger UI at `/swagger`) to populate it.

Logs are written to `src/TaskManagement.Api/Logs/log-yyyyMMdd.txt` (one file per day, console output mirrored to file), created automatically on first run — no setup needed.

### Backend tests

```bash
cd backend
dotnet test
```

Integration tests spin up a disposable SQL Server LocalDB database per test class (via `appsettings.Testing.json`, no secrets required) and tear it down afterward. No `appsettings.json` is needed to run tests — only to run the API itself.

### Frontend

```bash
cd frontend
cp .env.example .env.local
# edit .env.local if the API runs on a different URL

npm install
npm run dev
```

Open `http://localhost:3000`.

## Tech Stack & Key Packages

**Backend**
- ASP.NET Core 10 Web API, layered as Api / Application / Domain / Infrastructure
- EF Core 10 + SQL Server provider — Code First migrations, `AsNoTracking()` projections, `RowVersion` optimistic concurrency
- `Microsoft.AspNetCore.Authentication.JwtBearer` + `System.IdentityModel.Tokens.Jwt` for access tokens; hashed, rotated refresh tokens stored in the database
- `Microsoft.Extensions.Identity.Core`'s `PasswordHasher<T>` (PBKDF2) for password hashing
- FluentValidation for request validation, invoked from the service layer (not controllers)
- Swashbuckle for OpenAPI/Swagger with a Bearer security scheme
- xUnit, `WebApplicationFactory<Program>` for integration tests

**Frontend**
- NextJS 16, App Router, TypeScript strict mode
- Axios with request/response interceptors — attaches the access token, queues concurrent requests during a token refresh, redirects to `/login` on refresh failure
- Tailwind CSS

## Architecture & Trade-Offs

- **Auth/token storage**: the access token is kept in memory only (a module-level variable in the Axios client); the refresh token is persisted to `localStorage` so a page reload doesn't force a re-login. Storing a long-lived token in `localStorage` is readable by any script on the page (XSS risk) — an httpOnly cookie would be safer but requires CSRF handling and same-site cookie wiring across two local ports. Given the time trade-off, this was deferred; the refresh token is still short-lived-rotated and hashed at rest, limiting blast radius.
- **Concurrency**: `TaskItem.RowVersion` is a SQL Server `rowversion` column (`IsRowVersion()`), round-tripped to the client as base64 and sent back on update. The service sets it as the tracked entity's original value before saving, so a stale write throws `DbUpdateConcurrencyException`, mapped to `409 Conflict`.
- **Indexing**: composite indexes on `(UserId, Status, DueDateUtc)` and `(UserId, DueDateUtc)` cover the task list's common filter/sort patterns; a unique index on `Users.Email` (normalized lowercase) enforces one account per email and backs login lookups. `RefreshTokens.TokenHash` is uniquely indexed for O(1) lookup on refresh/logout.
- **Clean architecture boundary**: `Application` defines `IApplicationDbContext` (an interface over the subset of `DbContext` the services need) so business/query logic lives in `Application.Services` rather than directly in `Infrastructure`, while `Infrastructure.Persistence.AppDbContext` is the only place EF Core's SQL Server provider is wired up. This keeps filtering/sorting/pagination logic unit-testable in principle, at the cost of `Application` depending on EF Core's abstractions package (a common, pragmatic trade-off rather than a pure in-memory repository abstraction).
- **Error handling**: a single `IExceptionHandler` (`GlobalExceptionHandler`) maps `FluentValidation.ValidationException` → 400, `DomainValidationException` → 400, `UnauthorizedAccessException` → 401, `NotFoundException` → 404, `DbUpdateConcurrencyException` → 409, duplicate-registration `InvalidOperationException` → 409, and anything else falls through to ASP.NET Core's built-in `ProblemDetails` 500 handler, which never leaks stack traces outside Development.
- **Ownership isolation**: the acting user's id is read only from the verified JWT's `NameIdentifier` claim (`ICurrentUserService`), never from the request body or query string. Every task query/update/delete is scoped with `WHERE UserId = @currentUserId`, so a cross-user request returns a plain 404 — it cannot distinguish "not yours" from "doesn't exist."

## Assumptions & Deferred Work

- **Search case-sensitivity** relies on SQL Server's default case-insensitive collation (`SQL_Latin1_General_CP1_CI_AS` or similar) for the `Title.Contains()` filter. On a server configured with a case-sensitive collation, this would need an explicit `ToLower()` on both sides of the comparison.
- **Frontend automated tests** were not written (marked "Recommended," not required, in the spec) — deferred given time constraints. The highest-value additions would be: the Axios refresh-queueing logic, task list filter state, and the auth-guard redirect.
- **Docker Compose, structured logging/health checks, idempotency keys, and soft delete** (all listed as optional bonus items) were not implemented.
- **Rate limiting / account lockout** on login attempts was not implemented; a production deployment should add this to blunt credential-stuffing.
- For production scale, the next priorities would be: httpOnly-cookie refresh tokens with CSRF protection, a background job to prune expired/revoked refresh tokens, and response caching for the dashboard summary endpoint.
