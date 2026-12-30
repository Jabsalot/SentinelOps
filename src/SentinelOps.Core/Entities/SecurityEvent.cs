namespace SentinelOps.Core.Entities;

/// <summary>
/// Stores incoming security events. Tells us what our database entity currently expects.
/// </summary>
public class SecurityEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();

    // Identifier supplied by the originating system.
    public string? ExternalEventId { get; set; }

    // Example: FailedLogin, SuspiciousConnection.
    public string EventType { get; set; } = string.Empty;

    // When the original event occurred.
    public DateTimeOffset OccurredAt { get; set; }

    // When SentinelOps received the event.
    public DateTimeOffset IngestedAt { get; set; } = DateTimeOffset.UtcNow;

    // Original event data, retained as JSON.
    public string OriginalPayload { get; set; } = "{}";

    public SecurityEventProcessingStatus ProcessingStatus { get; set; }
        = SecurityEventProcessingStatus.Pending;

    // Null until the event has been analyzed.
    public int? RiskScore { get; set; }

    public ICollection<EventIndicator> EventIndicators { get; set; }
        = new List<EventIndicator>();
}

public enum SecurityEventProcessingStatus
{
    Pending,
    Processed,
    Failed
}
