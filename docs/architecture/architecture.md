# SentinelOps Architecture

SentinelOps is a **modular monolith** built with C# and .NET. The API is the application's entry point, with functionality separated into dedicated projects.

## Project Structure

| Project | Responsibility |
|---|---|
| `SentinelOps.Api` | ASP.NET Core API and application entry point |
| `SentinelOps.Cli` | Command-line client that communicates with the API |
| `SentinelOps.Core` | Domain entities and core abstractions |
| `SentinelOps.ThreatIntel` | Threat intelligence functionality |
| `SentinelOps.CloudScanner` | AWS cloud security scanning |
| `SentinelOps.Infrastructure` | Database access and external integrations |

## Project References

| Project | References |
|---|---|
| `Api` | Core, Application, Infrastructure, ThreatIntel, CloudScanner |
| `Application` | Core |
| `Infrastructure` | Core, Application |
| `ThreatIntel` | Core |
| `CloudScanner` | Core |
| `CLI` | None; communicates through HTTP |
| `Core` | Database access and external integrations |

## Architecture Principles

- **Separation of concerns:** Each project has a defined responsibility.
- **Dependency injection:** The API connects the application's modules.
- **Core independence:** Core does not depend on infrastructure or external SDKs.
- **Provider abstraction:** External integrations are isolated behind interfaces.
- **API-driven execution:** The CLI communicates with the API over HTTP rather than accessing the database or AWS directly.

## Why a Modular Monolith?

A modular monolith provides clear project boundaries without the operational complexity of microservices. It keeps development and deployment manageable while allowing the application to grow.