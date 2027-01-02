namespace SentinelOps.Core.Entities;

/// <summary>
/// A unique piece of threat intelligence extracted from an event.
/// This represents a unique IOC (Indicator of Compromise) that has 
/// been extracted from a security event.
/// Example: extracting an IP address.
/// </summary>
public class Indicator
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public IndicatorType Type { get; set; }

    public string Value { get; set; } = string.Empty;

    // Earliest time SetinelOps ingested an event containing this indicator
    public DateTimeOffset FirstSeenAt { get; set; }

    // Latest time SentinelOps ingested an event containing this indicator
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