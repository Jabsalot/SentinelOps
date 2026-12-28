namespace SentinelOps.Core.Entities;

public class AwsScanResource
{
    public Guid AwsScanId { get; set; }

    public Guid AwsResourceId { get; set; }

    // Resource configuration observed during this scan.
    public string ObservedConfiguration { get; set; } = "{}";

    // Navigation property to the scan.
    public AwsScan AwsScan { get; set; } = null!;

    // Navigation property to the resource.
    public AwsResource AwsResource { get; set; } = null!;
}
