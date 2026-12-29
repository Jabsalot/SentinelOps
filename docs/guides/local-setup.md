# SentinelOps Local Setup

Instructions for running SentinelOps locally on Windows using Git Bash.

## Prerequisites

- .NET SDK 10
- Docker Desktop
- Git
- Git Bash

## 1. Clone the Repository

```bash
git clone https://github.com/Jabsalot/SentinelOps.git
cd SentinelOps
```

## 2. Configure Environment Variables

Ensure your local `.env` file is configured with the PostgreSQL credentials expected by Docker Compose.

The `.env` file must not be committed to GitHub.

Configure the API connection string using .NET User Secrets:

```bash
dotnet user-secrets set "ConnectionStrings:SentinelOps" "Host=localhost;Port=5432;Database=sentinelops;Username=sentinelops;Password=<your-password>" --project src/SentinelOps.Api
```

Replace `<your-password>` with your local PostgreSQL password.

## 3. Start PostgreSQL

Make sure Docker Desktop is running.

```bash
docker compose up -d postgres
```

Verify the container:

```bash
docker compose ps
```

## 4. Restore Tools and Apply Database Migrations

```bash
dotnet tool restore
```

Apply the database migrations:

```bash
dotnet ef database update --project src/SentinelOps.Infrastructure --startup-project src/SentinelOps.Api
```

## 5. Build and Run the API

Build the solution:

```bash
dotnet build
```

Start the API:

```bash
dotnet run --project src/SentinelOps.Api --urls http://localhost:5080
```

## 6. Verify Database Connectivity

In another Git Bash terminal:

```bash
curl -i http://localhost:5080/health/database
```

A successful response currently returns HTTP 200 with database status `Connected`.

## Important Notes

- Docker Desktop must be running before database operations.
- Do not use `docker compose down -v` for routine troubleshooting. It deletes the database volume and its data.
- Keep passwords, API keys, and other credentials out of Git.
- .NET User Secrets are intended for local development, not production secret management.