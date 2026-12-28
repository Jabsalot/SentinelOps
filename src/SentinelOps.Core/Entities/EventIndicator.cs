namespace SentinelOps.Core.Entities;

/// <summary>
/// <para>Connects events to indicators through two foreign keys: SecurityEventId and IndicatorId.</para>
/// 
/// <para>Represents the many-to-many relationship between SecurityEvent and Indicator.
/// 
/// It does not need its own Guid Id (Primary Key) because it represets the unique
/// association between a particular security event and a particular indicator.
/// 
/// Each association is uniquely identified by the combination of SecurityEventId 
/// and IndicatorId. Using these two foreign keys as a composite primary key prevents
/// the same indicator from being associated with the same security event more than once.</para>
/// </summary>
public class EventIndicator
{
    // Using a composite primary key of SecurityEventId and IndicatorId to ensure uniqueness.
    // Ensures the same indicator is not associated with the same security event multiple times.
    public Guid SecurityEventId { get; set; }

    public Guid IndicatorId { get; set; }

    public string FieldName { get; set; } = string.Empty;

    public SecurityEvent SecurityEvent { get; set; } = null!;

    public Indicator Indicator { get; set; } = null!;
}