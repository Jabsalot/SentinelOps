**Status date:** December 29, 2026

This document summarizes the major milestones completed during the initial SentinelOps setup, the technologies used, and the next planned development areas.

## Completed Milestones

### 1. Project Creation and Architecture

**Status:** Completed

Created the SentinelOps .NET solution and established six projects:

| Project | Responsibility |
|---|---|
| `SentinelOps.Api` | Main application entry point and HTTP API |
| `SentinelOps.Cli` | Command-line interface |
| `SentinelOps.Core` | Core domain models and business logic |
| `SentinelOps.Infrastructure` | Database and external infrastructure |
| `SentinelOps.ThreatIntel` | Threat intelligence functionality |
| `SentinelOps.CloudScanner` | AWS security scanning functionality |

**Technologies and techniques:**
- C# and .NET 10
- .NET solution and project organization
- Modular monolith architecture
- Separation of concerns
- Dependency injection

The modular structure separates responsibilities into projects, making the application easier to maintain and extend.

### 2. Development Environment and Database Infrastructure

**Status:** Completed

Configured the local development environment and established PostgreSQL as the application database.

**What was completed:**
- Configured PostgreSQL to run in a Docker container.
- Created the `sentinelops` database.
- Configured database credentials and persistent storage.
- Added a database health check.
- Configured the API to connect to PostgreSQL.

**Technologies and techniques:**
- Docker Desktop
- Docker Compose
- PostgreSQL 18
- Git Bash
- .NET CLI
- Containerization

Docker provides an isolated, repeatable environment for running PostgreSQL locally.

### 3. Database Modeling and Relationships

**Status:** Completed

Designed the initial data model, created nine entities, and established their relationships.

| Entity | Purpose |
|---|---|
| `SecurityEvent` | Stores security events |
| `Indicator` | Stores threat indicators (IOCs) |
| `EventIndicator` | Connects events to indicators |
| `EnrichmentResult` | Stores threat intelligence enrichment |
| `AwsScan` | Represents an AWS scan |
| `AwsResource` | Stores discovered AWS resources |
| `AwsScanResource` | Connects scans to discovered resources |
| `SecurityFinding` | Stores identified security findings |
| `FindingEvent` | Connects findings to security events |

**Relationships and database design techniques:**
- One-to-many and many-to-many relationships
- Primary keys and foreign keys
- Composite primary keys for join entities
- Navigation properties
- Database indexes
- Unique constraints and check constraints
- PostgreSQL JSONB columns
- Referential integrity

This establishes the data structure needed to store security events, correlate indicators, record AWS scans, and track findings.

### 4. Entity Framework Configuration and Database Migrations

**Status:** Completed

Configured Entity Framework Core to translate the C# data model into PostgreSQL tables.

**What was completed:**
1. Created `SentinelOpsDbContext`.
2. Configured database tables, columns, and relationships.
3. Configured indexes, constraints, and JSONB storage.
4. Generated the initial migration, `InitialCreate`.
5. Applied the migration to PostgreSQL.
6. Verified that all nine application tables were created.

**Technologies and techniques:**
- Entity Framework Core 10
- Npgsql PostgreSQL provider
- Object-relational mapping (ORM)
- Fluent API configuration
- `DbContext` and `DbSet`
- EF Core migrations

Migrations provide a versioned way to apply future data-model changes to the database.

### 5. API and Infrastructure Integration

**Status:** Foundation completed

Connected the API and Infrastructure layers so the application can communicate with PostgreSQL.

**What was completed:**
- Registered the Infrastructure layer with the API.
- Configured the database connection string.
- Registered `SentinelOpsDbContext` through dependency injection.
- Configured a database health endpoint.
- Set up local development secrets using .NET User Secrets.

**Technologies and techniques:**
- ASP.NET Core Web API
- Dependency injection
- Configuration management
- .NET User Secrets
- Npgsql
- Database connectivity checks

The API accesses the database through the Infrastructure layer rather than implementing database access directly.

### 6. Git and GitHub

**Status:** Completed

Established version control and published the project to GitHub.

**What was completed:**
- Initialized the local Git repository.
- Created project commits.
- Created the remote GitHub repository.
- Authenticated using GitHub CLI.
- Connected the local repository to GitHub.
- Pushed the project to the `main` branch.
- Prepared README documentation.

**Technologies and techniques:**
- Git
- Git Bash
- GitHub
- GitHub CLI
- `.gitignore`
- Commits and remote repositories

**Repository:** https://github.com/Jabsalot/SentinelOps

## Technology Reference

| Technology | Purpose |
|---|---|
| C# | Primary programming language |
| .NET 10 | Application development platform |
| ASP.NET Core | Web API |
| Entity Framework Core | Object-relational mapper (ORM) |
| Npgsql | PostgreSQL integration for EF Core |
| PostgreSQL 18 | Relational database |
| Docker | Container runtime |
| Docker Compose | Container configuration and management |
| Git | Version control |
| GitHub | Remote repository hosting |
| .NET User Secrets | Local development secrets |
| GitHub CLI | GitHub operations from the terminal |

**Planned, not yet implemented:** AWS SDK for .NET and external threat-intelligence provider integrations.

## Current Project State

The initial architecture, local database environment, persistence model, API-to-database integration, and GitHub repository are established.

The database contains the nine application tables created by the initial migration, along with the EF Core migration-history table.

The following application workflows have not yet been implemented:
- Security event ingestion and validation
- IOC extraction and normalization
- Threat-intelligence provider integrations
- Enrichment orchestration and caching
- Risk scoring and finding generation
- AWS SDK integration and resource discovery
- AWS security checks
- CLI commands and API client workflows
- Reporting
- Automated unit and integration tests
- CI pipeline and deployment

## Next Major Development Milestones

1. **Security event ingestion** – Accept, validate, normalize, and store security events.
2. **Indicator extraction** – Identify and normalize indicators of compromise (IOCs).
3. **Threat intelligence integration** – Query external providers and enrich indicators.
4. **Security analysis** – Evaluate events and generate security findings.
5. **AWS cloud scanning** – Discover AWS resources and evaluate their security.
6. **CLI and reporting** – Interact with the platform through command-line tools and reports.
7. **Testing and delivery** – Add automated tests, CI, and deployment preparation.

## Database Development Concepts to Remember

These are three distinct steps in the database work completed so far:

1. **Database modeling:** Designing entities and defining their relationships in C#.
2. **ORM configuration:** Using Entity Framework Core to map those models to database structures.
3. **Database migration:** Applying those structures to PostgreSQL so the actual database tables exist.

All three steps have been completed for the initial persistence model.

---

*This document records the initial SentinelOps foundation. Update it as major project milestones are completed.*