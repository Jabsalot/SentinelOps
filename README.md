# SentinelOps

SentinelOps is a modular security operations platform built with C# and .NET. Its goal is to combine threat intelligence, security event analysis, and AWS cloud security scanning into one platform.

## Technologies

- C# / .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- Docker / Docker Compose
- AWS SDK for .NET
- Git / GitHub

## Getting Started

**Prerequisites:** .NET SDK, Docker Desktop, and Git.

1. Clone the repository:

   ```bash
   git clone https://github.com/Jabsalot/SentinelOps.git
   cd SentinelOps
   ```

2. Start the PostgreSQL database:

   ```bash
   docker compose up -d postgres
   ```

3. Apply database migrations:

   ```bash
   dotnet ef database update --project src/SentinelOps.Infrastructure --startup-project src/SentinelOps.Api
   ```

4. Run the API:

   ```bash
   dotnet run --project src/SentinelOps.Api --urls http://localhost:5080
   ```

## Project Status

SentinelOps is currently under active development. Core architecture and database persistence are established; application features are being implemented.