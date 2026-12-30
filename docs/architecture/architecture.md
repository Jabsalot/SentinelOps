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

# SentinelOps Projects

SentinelOps Baseline Architecture:
- Core: What concepts does our system understand?
- API: How does the outside world communicate with our system?
- Application: What does our system do?
- Infrastructure: How does our system technically accomplish those tasks?
- ThreatIntel: How does our system investigate threats?
- CloudScanner: How does our system inspect cloud environments?
- CLI: How can someone operate our system from a terminal?

## SentinelOps.Core (The Domain)

Core defines the domain concepts and, where appropriate, the business rules governing them.
For example, SecurityEvent isn't simply a database record. It represents something meaningful in the security domain, regardless of how we eventually store it.

- Example
    1. SecurityEvent
    2. SecurityFinding
    3. Indicator
    4. etc...

- Core is not exclusively for storing data. It can also contain domain rules, enumerations, and other conepts that define how the security domain works
- Improtance Principle: Core should not need to know whether we're using PostgreSQL, AWS, HTTP, or any particular external technology.

## SentinelOps.API (ENTRY POINT)

The API is responsible for communication with external clients. It is where we handle receiving requests from outside sources and returning proper responces.

- The API is our communication boundary. It handles HTTP concerns such as:
    - Request and response formats.
    - HTTP status codes.
    - Input validation at the API boundary.
    - Authentication and authorization at the API boundary, when implemented.
    - Mapping incoming requests into application workflows.

- Imagine an external security product sends SentinelOps a security event. The API is responsible for:
    1. Receiving the HTTP request.
    2. Reading and validating the incoming request.
    3. Converting the request into something the application can process.
    4. Calling the appropriate application workflow.
    5. Returning an HTTP response.

## SentinelOps.Application (Workflows)

This is where we define the services we provide and the interfaces required to work with said services.

- Application defines and coordinates use cases. Examples include:
    - Ingesting security events.
    - Extracting indicators.
    - Enriching indicators with threat intelligence.
    - Creating security findings.
    - Processing cloud scan results.
- It can also define interfaces representing capabilities it needs from other layers.

- Example, when a security evetn arrives, we need to (This example is implemented in `IngestSecurityEventService.cs`):
    1. Assign an internal identifier.
    2. Record when the event was ingested.
    3. Normalize its timestamp to UTC
    4. Set its initial processing status.
    5. Save it through the persistence abstraction.

## SentinelOps.Infrastructure (Technical Implementation)

Infratructure provides the technical details on how to save an event. 

- Example:
    1. Connecting to PostgreSQL
    2. Configuring Entity Framework Core
    3. Managing the database context
    4. Implementing repository interfaces
    5. Executing database operations

- We handle this in `SecurityEventRepository.cs`. It implements `ISecurityEventRepository` and uses `SentinelOpsDbContext`
  to save the entitiy.

- This distinction is important:
    1. Application Says: "I need a security event saved"
    2. Infrastructure Says: "Here is how I save that event in PostgreSQL"

## SentinelOps.ThreatIntel (Threat Intelligence)

Handles threat intelligence capabilities.

- For example, SentinelOps might eventually take an IP address found in a security event and investigate it against threat intelligence sources.

- It could retrieve information such as;
    - Whether an IP is associated with known malicious activity.
    - Whether a domain has a suspicious reputation.
    - Whether a file hash is associated with malware.
    - Whether an indicator has known threat actor associations.

## SentinelOps.CloudScanner (Cloud Scanning)

Handles cloud security scanning.

- For example, SentinelOpscoudl scan AWS resources and identify potential security problems:
    - Publicly accessible storage.
    - Misconfigured security groups.
    - Excessive IAM permissions.
    - Unencrypted resources.
    - Other cloud configuration weaknesses.

- This project provides information that the wider SentinelOps application can use.

## SentinelOps.Cli (Command-Line Client)

CLI is a separate way of interacting with SentinelOps.

- Instad of opening an HTTP Client manually or using another application, a user could run commands from a terminal.

- As an example a future command like look like this: `sentinelops events list`

## Example Workflow of the following projects

Consider the implementation of Milestone 3: `Security-Event Ingestion Workflow`

An External Application sends:

``` 
{
  "externalEventId": "event-123",
  "eventType": "SuspiciousLogin",
  "occurredAt": "2026-12-30T10:00:00-07:00",
  "sourceIpAddress": "192.168.1.100"
}
```

Here is what happens behind the scenes:
1. API receives the request:
    - `CreateSecurityEventRequest` represents the incoming data. The API validates it and creates a `SecurityEvent`.
2. Application Executees the workflow
    - `IngestSecurityEventService` assigns the internal ID, sets the ingestion timestamp and processing status,
    and convets the event timestamp to UTC.
3. Application calls the repository interface
    - It calls `ISecurityEventRepository.AddSync()`. It doesn't need to know how the database works.
4. Infrastructure saves the event
    - `SecurityEventRepository` uses `SentinelOpsDbContext` and Entity Framework Core to persist the event in PostgreSQL.
5. API returns the respose
    - The external client receives HTTP 201 Created and the internal event ID.    