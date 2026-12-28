namespace SentinelOps.Core.Entities;

/// <summary>
/// Stores unique indicators, such as IPs, domains, and hashes.
/// This represents what we are investigating in the security events.
/// </summary>
public class Indicator
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public IndicatorType Type { get; set; }

    public string Value { get; set; } = string.Empty;

    public DateTimeOffset FirstSeenAt { get; set; }

    public DateTimeOffset LastSeenAt { get; set; }

    public ICollection<EventIndicator> EventIndicators { get; set; }
        = new List<EventIndicator>();

    public ICollection<EnrichmentResult> EnrichmentResults { get; set; }
        = new List<EnrichmentResult>();
}

public enum IndicatorType
{
    IpAddress,
    Domain,
    Url,
    FileHash,
    EmailAddress
}