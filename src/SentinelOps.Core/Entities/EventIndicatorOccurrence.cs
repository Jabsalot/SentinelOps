namespace SentinelOps.Core.Entities;

/// <summary>
/// A specific location in the original event payload where that indicator appeared.
/// </summary>
public class EventIndicatorOccurrence
{
    public Guid Id { get; set; }

    public Guid SecurityEventId { get; set; }
    public Guid IndicatorId { get; set; }

    public string FieldName { get; set; } = string.Empty;

    public EventIndicator EventIndicator { get; set; } = null!;
}