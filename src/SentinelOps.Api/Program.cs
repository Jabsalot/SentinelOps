using System.Net;
using System.Text.Json;
using System.Globalization;
using System.Text.RegularExpressions;
using SentinelOps.Api.DTOs.SecurityEvents;
using SentinelOps.Core.Entities;
using SentinelOps.Infrastructure;
using SentinelOps.Application.Services;
using SentinelOps.Infrastructure.Persistence;
using SentinelOps.Application.Interfaces;
using SentinelOps.ThreatIntel.Extractor;

/*
    Tells us how the API starts, registers services, and defines endpoints.
    This is the entry point for the application.
*/

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<IIndicatorExtractor, IndicatorExtractor>();
builder.Services.AddScoped<IngestSecurityEventService>();

var app = builder.Build();

// The currently supported event types. This is a simple example of how we might validate incoming events.
var supportedEventTypes = new Dictionary<string, string>(
    StringComparer.OrdinalIgnoreCase)
{
    ["SuspiciousLogin"] = "SuspiciousLogin",
    ["MalwareDetected"] = "MalwareDetected",
    ["PrivilegeEscalation"] = "PrivilegeEscalation",
    ["NetworkAnomaly"] = "NetworkAnomaly",
    ["ConfigurationChange"] = "ConfigurationChange"
};

app.MapPost("/api/security-events", async (
    CreateSecurityEventRequest request,
    IngestSecurityEventService ingestionService,
    CancellationToken cancellationToken) =>
{
    // Validate the incoming event.
    var errors = new Dictionary<string, string[]>();

    // Get correct timestamp for the request.
    DateTimeOffset occurredAt = default;

    var hasExplicitTimezone =
        Regex.IsMatch(
            request.OccurredAt,
            @"(Z|[+-]\d{2}:\d{2})$",
            RegexOptions.IgnoreCase);

    var isValidTimestamp =
        hasExplicitTimezone &&
        DateTimeOffset.TryParse(
            request.OccurredAt,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out occurredAt);

    if (!isValidTimestamp)
    {
        errors["OccurredAt"] = [
            "A valid ISO 8601 timestamp with an explicit timezone is required."
        ];
    }

    // Check the request every type and length constraints, as well as supported event types.

    if (string.IsNullOrWhiteSpace(request.EventType))
    {
        errors["EventType"] = ["Event type is required."];
    }
    else if (request.EventType.Length > 100)
    {
        errors["EventType"] = ["Event type cannot exceed 100 characters."];
    }
    else if (!supportedEventTypes.ContainsKey(request.EventType.Trim()))
    {
        errors["EventType"] = [
            "Unsupported event type. Supported types are: " +
            string.Join(", ", supportedEventTypes.Values)
        ];
    }

    if (request.ExternalEventId?.Length > 255)
    {
        errors["ExternalEventId"] = ["External event ID cannot exceed 255 characters."];
    }

    if (request.Description?.Length > 2000)
    {
        errors["Description"] = ["Description cannot exceed 2000 characters."];
    }

    if (!string.IsNullOrWhiteSpace(request.SourceIpAddress) &&
        !IPAddress.TryParse(request.SourceIpAddress, out _))
    {
        errors["SourceIpAddress"] = ["A valid IP address is required."];
    }

    if (errors.Count > 0)
    {
        return Results.ValidationProblem(errors);
    }

    // Convert the request DTO into a domain entity.
    var securityEvent = new SecurityEvent
    {
        ExternalEventId = request.ExternalEventId,
        EventType = supportedEventTypes[request.EventType.Trim()],
        OccurredAt = occurredAt,

        // Preserve the submitted fields and additional JSON properties.
        OriginalPayload = JsonSerializer.Serialize(
            request,
            new JsonSerializerOptions(JsonSerializerDefaults.Web))
    };

    // Execute the ingestion workflow.
    var eventId = await ingestionService.ExecuteAsync(
        securityEvent,
        cancellationToken);

    // Return the result to the external application.
    return Results.Created(
        (string?)null,
        new
        {
            InternalEventId = eventId,
            ExternalEventId = securityEvent.ExternalEventId,
            ProcessingStatus = securityEvent.ProcessingStatus.ToString(),
            IngestionTimestamp = securityEvent.IngestedAt
        });
})
.WithName("CreateSecurityEvent");

app.MapGet("/health/database", async (
    SentinelOpsDbContext dbContext,
    CancellationToken cancellationToken) =>
{
    // attempts to establish connection to the configured database without modifying any data.
    var canConnect = await dbContext.Database.CanConnectAsync(
        cancellationToken);

    return canConnect
        ? Results.Ok(new { status = "Connected", database = "PostgreSQL" })
        : Results.Problem("Unable to connect to the database.");
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
