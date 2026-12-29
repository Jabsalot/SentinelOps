# SentinelOps Database Design

SentinelOps uses **PostgreSQL 18** for data storage and **Entity Framework Core 10** for object-relational mapping.

## Database Entities

| Entity | Purpose |
|---|---|
| `SecurityEvent` | Stores security events |
| `Indicator` | Stores indicators of compromise (IOCs) |
| `EventIndicator` | Connects security events to indicators |
| `EnrichmentResult` | Stores threat intelligence lookup results |
| `AwsScan` | Represents an AWS security scan |
| `AwsResource` | Stores discovered AWS resources |
| `AwsScanResource` | Connects scans to discovered resources |
| `SecurityFinding` | Stores identified security findings |
| `FindingEvent` | Connects findings to security events |

## Entity Relationships

- `SecurityEvent` ↔ `Indicator`: Many-to-many through `EventIndicator`.
- `Indicator` → `EnrichmentResult`: One-to-many.
- `AwsScan` ↔ `AwsResource`: Many-to-many through `AwsScanResource`.
- `SecurityFinding` ↔ `SecurityEvent`: Many-to-many through `FindingEvent`.
- `SecurityFinding` can optionally reference an AWS scan and resource.

The association entities use composite primary keys rather than separate generated IDs.

## Database Technologies and Techniques

- **Entity Framework Core:** Maps C# entities to database tables.
- **Npgsql:** Connects Entity Framework Core to PostgreSQL.
- **Fluent API:** Configures relationships, columns, and constraints.
- **Foreign keys:** Maintain relationships between tables.
- **Indexes and unique constraints:** Improve query performance and prevent duplicate records.
- **JSONB:** Stores structured event payloads, enrichment results, configurations, and finding evidence.
- **Migrations:** Track and apply database schema changes.

## Migration Status

The initial migration, `20261229190506_InitialCreate`, has been successfully applied.

All nine application tables have been created and verified in PostgreSQL.