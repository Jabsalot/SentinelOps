namespace SentinelOps.Core.Entities;

public class AwsScan
{
    public Guid Id { get; set; } = Guid.NewGuid();

    // AWS account being scanned.
    public string AwsAccountId { get; set; } = string.Empty;

    // AWS regions included in this scan, stored as JSON.
    public string Regions { get; set; } = "[]";

    // When the scan started.
    public DateTimeOffset StartedAt { get; set; }

    // When the scan completed.
    public DateTimeOffset? CompletedAt { get; set; }

    // Current scan status.
    public AwsScanStatus Status { get; set; }
        = AwsScanStatus.Pending;

    // Resources discovered during this scan.
    public ICollection<AwsScanResource> ScanResources { get; set; }
        = new List<AwsScanResource>();
}

public enum AwsScanStatus
{
    Pending,
    Running,
    Completed,
    Failed,
    PartiallyCompleted
}
