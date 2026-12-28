namespace SentinelOps.Core.Entities;

public class AwsResource
{
    public Guid Id { get; set; } = Guid.NewGuid();

    // AWS account that owns this resource.
    public string AwsAccountId { get; set; } = string.Empty;

    // AWS region where the resource exists.
    public string Region { get; set; } = string.Empty;

    // Type of AWS resource, such as S3Bucket or EC2Instance.
    public string ResourceType { get; set; } = string.Empty;

    // AWS resource identifier, typically its ARN.
    public string ResourceIdentifier { get; set; } = string.Empty;

    // Scans in which this resource was discovered.
    public ICollection<AwsScanResource> ScanResources { get; set; }
        = new List<AwsScanResource>();
}
