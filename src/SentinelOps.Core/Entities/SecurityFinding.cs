namespace SentinelOps.Core.Entities;

public class SecurityFinding
{
    public Guid Id { get; set; } = Guid.NewGuid();

    // Subsystem that generated the finding.
    public SecurityFindingSource Source { get; set; }

    // Classification of the security issue.
    public string Category { get; set; } = string.Empty;

    // Identifier for the security check, when applicable.
    public string? CheckId { get; set; }

    // Short and detailed descriptions.
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    // Risk level and current remediation status.
    public SecurityFindingSeverity Severity { get; set; }

    public SecurityFindingStatus Status { get; set; }
        = SecurityFindingStatus.Open;

    // Supporting evidence stored as JSON.
    public string Evidence { get; set; } = "{}";

    // Recommended corrective action.
    public string? Remediation { get; set; }

    // Finding lifecycle timestamps.
    public DateTimeOffset CreatedAt { get; set; }
        = DateTimeOffset.UtcNow;

    public DateTimeOffset UpdatedAt { get; set; }
        = DateTimeOffset.UtcNow;

    public DateTimeOffset? ResolvedAt { get; set; }

    // Optional AWS relationships.
    public Guid? AwsScanId { get; set; }

    public Guid? AwsResourceId { get; set; }

    public AwsScan? AwsScan { get; set; }

    public AwsResource? AwsResource { get; set; }

    public AwsScanResource? AwsScanResource { get; set; }

    // Security events associated with this finding.
    public ICollection<FindingEvent> FindingEvents { get; set; }
        = new List<FindingEvent>();
}

public enum SecurityFindingSource
{
    ThreatIntelligence,
    AwsSecurityScan
}

public enum SecurityFindingSeverity
{
    Informational,
    Low,
    Medium,
    High,
    Critical
}

public enum SecurityFindingStatus
{
    Open,
    Acknowledged,
    Resolved,
    FalsePositive
}
