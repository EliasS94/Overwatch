# Overwatch

A full-stack starter application: **.NET 10 Web API** (clean/DDD architecture, JWT auth, EF Core) + **React 19 / Vite frontend**. The database runs in Docker by default and can be switched between SQL Server and PostgreSQL through configuration alone.

## Repository layout

```
overwatch/
├── backend/
│   ├── Overwatch.slnx                  # solution (.NET 10 XML format)
│   ├── Overwatch.Domain/               # entities, enums, repository/UoW interfaces — no dependencies
│   ├── Overwatch.Application/          # use cases (AuthService), ITokenService, IPasswordHasher
│   ├── Overwatch.Infrastructure/       # EF Core DbContext, repositories, JWT, password hashing, migrations
│   └── Overwatch.API/                  # controllers, DTOs, Program.cs, appsettings
├── frontend/overwatch-client/          # React 19 + Vite + TypeScript SPA
├── docker-compose.yml                  # SQL Server (default) + PostgreSQL (opt-in profile)
├── .env.example                        # template for local secrets (copy to .env)
└── changes.md                          # detailed changelog of the restructure
```

Dependency direction is strictly enforced by project references: `API → Application → Domain` and `Infrastructure → Application → Domain`. The Domain project has **zero** package dependencies.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (tested with 10.0.4xx)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) — for the default SQL Server setup
- Node.js 20+ and npm — for the frontend
- Optional: `dotnet tool install --global dotnet-ef` if you plan to add migrations

## Getting started

### 1. Start the database (Docker, default)

```bash
# from the repo root
copy .env.example .env        # then edit passwords if desired
docker compose up -d mssql    # SQL Server 2022 on localhost:1433
```

The `OverwatchDb` database is created automatically when you first run the API with migrations (step 2), or apply them explicitly:

```bash
dotnet ef database update --project backend/Overwatch.Infrastructure --startup-project backend/Overwatch.API
```

### 2. Run the backend

```bash
dotnet run --project backend/Overwatch.API
```

The API listens on **http://localhost:5089** (HTTPS profile also available). OpenAPI document: `http://localhost:5089/openapi/v1.json`.

### Testing endpoints with Swagger UI (Development only)

In the Development environment the API serves an interactive **Swagger UI** at:

```
http://localhost:5089/swagger
```

It is powered by the built-in .NET 10 OpenAPI generator (`AddOpenApi`) plus the lightweight `Swashbuckle.AspNetCore.SwaggerUI` package — there is no second document generator to keep in sync. The UI is **not mapped outside Development**, so it never leaks into Production.

#### Step-by-step: test a protected endpoint

1. **Start the API** (`dotnet run --project backend/Overwatch.API`) and open `http://localhost:5089/swagger` in your browser.
2. **Register a user** — expand `POST /api/auth/register`, click **Try it out**, enter a JSON body and hit **Execute**:
   ```json
   { "email": "me@example.com", "password": "Password123!" }
   ```
   A **201** response means the account was created (a **409** means the email already exists — that's fine, just log in).
3. **Log in to get a token** — expand `POST /api/auth/login`, click **Try it out**, use the same credentials, and **Execute**. Copy the `token` value from the 200 response body.
4. **Authorize** — click the padlock **Authorize** button at the top right, paste the token (without the `Bearer ` prefix) and press **Authorize**, then **Close**.
5. **Call a protected endpoint** — expand `GET /api/user/profile` (it shows a lock icon), click **Try it out** → **Execute**. You should get a **200** with your id/email. A **401** means the token is missing or expired (tokens live 60 minutes by default).

> **Tip:** endpoints that require `[Authorize]` automatically show the lock icon and attach your token; anonymous endpoints (`/api/auth/*`) never ask for one. Request/response schemas, validation rules and XML `<summary>` descriptions from controllers and DTOs are rendered inline.

The raw OpenAPI 3 document stays available at `http://localhost:5089/openapi/v1.json` if you prefer tools like Postman, Bruno or code generators.

### 3. Run the frontend

```bash
cd frontend/overwatch-client
npm install                    # first time only
copy .env.example .env         # optional; defaults to http://localhost:5089
npm run dev
```

The SPA runs on **http://localhost:5173** (Vite default) and is pre-allowed by the API's CORS policy.

## API reference

| Method | Route | Auth | Description |
|---|---|---|---|
| POST | `/api/auth/register` | — | Register a new user (`email`, `password` ≥ 8 chars). Returns **201**, or **409** if the email exists (case-insensitive), **400** on validation errors. Rate limited: 50 req / 5 min per IP. |
| POST | `/api/auth/login` | — | Verify credentials, returns a JWT (`token`, `id`, `email`, `role`). **401** on bad credentials. Same rate limit. |
| GET | `/api/user/profile` | Bearer | Returns the authenticated user's id/email from token claims. **401** without/with an invalid token. |

Example flow (PowerShell):

```powershell
Invoke-RestMethod -Uri http://localhost:5089/api/auth/register -Method Post `
  -ContentType 'application/json' -Body '{"email":"me@example.com","password":"Password123!"}'

$login = Invoke-RestMethod -Uri http://localhost:5089/api/auth/login -Method Post `
  -ContentType 'application/json' -Body '{"email":"me@example.com","password":"Password123!"}'

Invoke-RestMethod -Uri http://localhost:5089/api/user/profile `
  -Headers @{ Authorization = "Bearer $($login.token)" }
```

> **No admin user exists** (seeding is intentionally out of scope). To create one, register normally and then run `UPDATE Users SET Role = 0 WHERE Email = 'you@example.com'` in the database.

## Database options

The provider is chosen entirely by configuration — see `backend/Overwatch.API/appsettings.Development.json`:

| Setting | Values |
|---|---|
| `Database:Provider` | `SqlServer` (default) or `Postgres` |
| `ConnectionStrings:DefaultConnection` | matching connection string for the chosen provider |

### Option A — SQL Server in Docker (default)

Already configured. Connection string targets `localhost,1433`, user `sa`, password from `.env`. Data persists in the `mssql-data` Docker volume across restarts.

### Option B — LocalDB (no Docker)

Uncomment the LocalDB connection string in `appsettings.Development.json` and run:

```bash
dotnet ef database update --project backend/Overwatch.Infrastructure --startup-project backend/Overwatch.API
```

### Option C — PostgreSQL

1. Start it: `docker compose --profile postgres up -d postgres` (port 5432, db `overwatch`, password from `.env`).
2. In `appsettings.Development.json` set `"Database": { "Provider": "Postgres" }` and switch the connection string to:
   `Host=localhost;Port=5432;Database=overwatch;Username=postgres;Password=<your .env password>`
3. **Regenerate migrations for Npgsql** — the initial migration was generated against SQL Server types (`datetime2`, etc.). Either delete `Data/Migrations` and re-run `dotnet ef migrations add InitialCreate` with a Postgres design-time connection, or keep both providers in mind when adding future migrations:

   ```powershell
   $env:OVERWATCH_DESIGN_CONNECTION = "Host=localhost;Port=5432;Database=overwatch;Username=postgres;Password=<pwd>"
   dotnet ef migrations add <Name> --project backend/Overwatch.Infrastructure --startup-project backend/Overwatch.API
   Remove-Item Env:\OVERWATCH_DESIGN_CONNECTION
   ```

PostgreSQL gotchas already handled or to watch for:

- **Case sensitivity:** unlike SQL Server, Postgres string comparison is case-sensitive. The domain normalizes emails (trim + lowercase) in `User.Create` and the repository lookup, so login/registration behave identically on both providers.
- **Types:** Npgsql maps `Guid` → native `uuid`, `DateTime` → `timestamp with time zone` when using UTC values — prefer storing UTC everywhere.
- **Migrations are provider-specific.** A migration generated for SQL Server should not be applied to Postgres; keep one migration history per target or regenerate as shown above.

## Configuration reference (`appsettings.Development.json`)

| Key | Purpose |
|---|---|
| `Database:Provider` | `SqlServer` \| `Postgres` — selects the EF provider in `AddInfrastructure()` |
| `ConnectionStrings:DefaultConnection` | Active database connection string |
| `JwtSettings:Secret` | HMAC-SHA256 signing key (≥ 32 bytes). **Dev only** — use user-secrets or environment variables (`JwtSettings__Secret`) in production. |
| `JwtSettings:Issuer` / `Audience` / `TokenLifetimeMinutes` | Token validation parameters, shared by issuer and validator |
| `AllowedOrigins` | CORS allow-list (frontend origin) |

## Useful commands

```bash
dotnet build backend/Overwatch.slnx                 # build everything
docker compose up -d mssql                          # start SQL Server
docker compose --profile postgres up -d             # start PostgreSQL instead
docker compose down                                 # stop containers (data kept in volumes)
docker volume rm overwatch_mssql-data               # wipe the database
dotnet ef migrations add <Name> --project backend/Overwatch.Infrastructure --startup-project backend/Overwatch.API
```

## Troubleshooting

- **`sa` login fails after changing `.env`:** the password is baked into the SQL Server data volume on first init. Either revert `.env`, or `docker compose down && docker volume rm overwatch_mssql-data && docker compose up -d mssql`.
- **Port 1433/5432 already in use:** change the host port mapping in `docker-compose.yml` and the connection string accordingly.
- **CORS errors from the frontend:** ensure its origin (default `http://localhost:5173`) is listed in `AllowedOrigins`.
- **401 on `/api/user/profile`:** send `Authorization: Bearer <token>` with the token returned by login; tokens expire after 60 minutes by default.