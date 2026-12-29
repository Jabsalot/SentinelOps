namespace SentinelOps.Core.Entities;

public class FindingEvent
{
    public Guid FindingId { get; set; }

    public Guid SecurityEventId { get; set; }

    // Navigation property to the finding.
    public SecurityFinding SecurityFinding { get; set; } = null!;

    // Navigation property to the security event.
    public SecurityEvent SecurityEvent { get; set; } = null!;
}
