using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SentinelOps.Api.DTOs.SecurityEvents;

/// <summary>
/// Defines the information an external application can submit
/// when creating a security event.
/// </summary>
public class CreateSecurityEventRequest
{
    [StringLength(255)]
    public string? ExternalEventId { get; set; }

    [Required]
    [StringLength(100)]
    public required string EventType { get; set; }

    [Required]
    public required string OccurredAt { get; set; }

    public string? SourceIpAddress { get; set; }

    public string? DestinationDomain { get; set; }

    public string? UserEmail { get; set; }

    [StringLength(2000)]
    public string? Description { get; set; }

    // Preserves additional vendor-specific JSON properties.
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}