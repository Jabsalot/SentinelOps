using Microsoft.EntityFrameworkCore;
using SentinelOps.Core.Entities;

namespace SentinelOps.Infrastructure.Persistence;

/// <summary>
/// Tells us what our database entity currently expects to look like.
/// This shows how Entity Framework Core interacts with our database.
/// </summary>
public class SentinelOpsDbContext : DbContext
{
    public SentinelOpsDbContext(
        DbContextOptions<SentinelOpsDbContext> options)
        : base(options)
    {
    }

    /*
        DbSet<T>:
        Represents a collection of entities that EF Core can query and persist.
        Gives convenient access to the three entity types through the database
        context.
    */

    public DbSet<SecurityEvent> SecurityEvents => Set<SecurityEvent>();
    public DbSet<Indicator> Indicators => Set<Indicator>();
    public DbSet<EventIndicator> EventIndicators => Set<EventIndicator>();
    public DbSet<EventIndicatorOccurrence> EventIndicatorOccurrences => Set<EventIndicatorOccurrence>();
    public DbSet<EnrichmentResult> EnrichmentResults => Set<EnrichmentResult>();
    public DbSet<AwsScan> AwsScans => Set<AwsScan>();
    public DbSet<AwsResource> AwsResources => Set<AwsResource>();
    public DbSet<AwsScanResource> AwsScanResources => Set<AwsScanResource>();
    public DbSet<SecurityFinding> SecurityFindings => Set<SecurityFinding>();
    public DbSet<FindingEvent> FindingEvents => Set<FindingEvent>();


    // How we define our C# entities will translate into database structure
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<SecurityEvent>(entity =>
        {
            entity.ToTable("security_events");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasColumnName("id");

            entity.Property(e => e.ExternalEventId)
                .HasColumnName("external_event_id")
                .HasMaxLength(255);

            entity.Property(e => e.EventType)
                .HasColumnName("event_type")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.OccurredAt)
                .HasColumnName("occurred_at")
                .IsRequired();

            entity.Property(e => e.IngestedAt)
                .HasColumnName("ingested_at")
                .IsRequired();

            entity.Property(e => e.OriginalPayload)
                .HasColumnName("original_payload")
                .HasColumnType("jsonb")
                .IsRequired();

            entity.Property(e => e.ProcessingStatus)
                .HasColumnName("processing_status")
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(e => e.RiskScore)
                .HasColumnName("risk_score");

            entity.HasIndex(e => e.OccurredAt);
            entity.HasIndex(e => e.IngestedAt);
            entity.HasIndex(e => e.ProcessingStatus);
        });

        modelBuilder.Entity<Indicator>(entity =>
        {
            entity.ToTable("indicators");

            entity.HasKey(i => i.Id);

            entity.Property(i => i.Id)
                .HasColumnName("id");

            entity.Property(i => i.Type)
                .HasColumnName("type")
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(i => i.Value)
                .HasColumnName("value")
                .HasMaxLength(2048)
                .IsRequired();

            entity.Property(i => i.FirstSeenAt)
                .HasColumnName("first_seen_at")
                .IsRequired();

            entity.Property(i => i.LastSeenAt)
                .HasColumnName("last_seen_at")
                .IsRequired();

            entity.HasIndex(i => new { i.Type, i.Value })
                .IsUnique();
        });

        modelBuilder.Entity<EventIndicator>(entity =>
        {
            entity.ToTable("event_indicators");

            entity.HasKey(ei => new
            {
                ei.SecurityEventId,
                ei.IndicatorId
            });

            entity.Property(ei => ei.SecurityEventId)
                .HasColumnName("security_event_id");

            entity.Property(ei => ei.IndicatorId)
                .HasColumnName("indicator_id");

            entity.HasOne(ei => ei.SecurityEvent)
                .WithMany(e => e.EventIndicators)
                .HasForeignKey(ei => ei.SecurityEventId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(ei => ei.Indicator)
                .WithMany(i => i.EventIndicators)
                .HasForeignKey(ei => ei.IndicatorId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<EventIndicatorOccurrence>(entity =>
        {
            entity.ToTable("event_indicator_occurrences");

            entity.HasKey(eio => eio.Id);

            entity.Property(eio => eio.Id)
                .HasColumnName("id");

            entity.Property(eio => eio.SecurityEventId)
                .HasColumnName("security_event_id");

            entity.Property(eio => eio.IndicatorId)
                .HasColumnName("indicator_id");

            entity.Property(eio => eio.FieldName)
                .HasColumnName("field_name")
                .HasMaxLength(128)
                .IsRequired();

            entity.HasOne(eio => eio.EventIndicator)
                .WithMany(ei => ei.Occurrences)
                .HasForeignKey(eio => new
                {
                    eio.SecurityEventId,
                    eio.IndicatorId
                })
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<EnrichmentResult>(entity =>
        {
            entity.ToTable("enrichment_results");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasColumnName("id");

            entity.Property(e => e.IndicatorId)
                .HasColumnName("indicator_id");

            entity.Property(e => e.ProviderName)
                .HasColumnName("provider_name")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.LookupStatus)
                .HasColumnName("lookup_status")
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(e => e.RetrievedAt)
                .HasColumnName("retrieved_at")
                .IsRequired();

            entity.Property(e => e.ExpiresAt)
                .HasColumnName("expires_at");

            entity.Property(e => e.ResultData)
                .HasColumnName("result_data")
                .HasColumnType("jsonb")
                .IsRequired();

            entity.HasOne(e => e.Indicator)
                .WithMany(i => i.EnrichmentResults)
                .HasForeignKey(e => e.IndicatorId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.IndicatorId);

            entity.HasIndex(e => new
            {
                e.ProviderName,
                e.RetrievedAt
            });
        });

        modelBuilder.Entity<AwsScan>(entity =>
        {
            entity.ToTable("aws_scans");

            entity.HasKey(s => s.Id);

            entity.Property(s => s.Id)
                .HasColumnName("id");

            entity.Property(s => s.AwsAccountId)
                .HasColumnName("aws_account_id")
                .HasMaxLength(12)
                .IsRequired();

            entity.Property(s => s.Regions)
                .HasColumnName("regions")
                .HasColumnType("jsonb")
                .IsRequired();

            entity.Property(s => s.StartedAt)
                .HasColumnName("started_at")
                .IsRequired();

            entity.Property(s => s.CompletedAt)
                .HasColumnName("completed_at");

            entity.Property(s => s.Status)
                .HasColumnName("status")
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            entity.HasIndex(s => s.AwsAccountId);

            entity.HasIndex(s => new
            {
                s.AwsAccountId,
                s.StartedAt
            });
        });

        modelBuilder.Entity<AwsResource>(entity =>
        {
            entity.ToTable("aws_resources");

            entity.HasKey(r => r.Id);

            entity.Property(r => r.Id)
                .HasColumnName("id");

            entity.Property(r => r.AwsAccountId)
                .HasColumnName("aws_account_id")
                .HasMaxLength(12)
                .IsRequired();

            entity.Property(r => r.Region)
                .HasColumnName("region")
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(r => r.ResourceType)
                .HasColumnName("resource_type")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(r => r.ResourceIdentifier)
                .HasColumnName("resource_identifier")
                .HasMaxLength(2048)
                .IsRequired();

            entity.HasIndex(r => new
            {
                r.AwsAccountId,
                r.Region,
                r.ResourceType,
                r.ResourceIdentifier
            })
            .IsUnique();
        });

        modelBuilder.Entity<AwsScanResource>(entity =>
        {
            entity.ToTable("aws_scan_resources");

            entity.HasKey(sr => new
            {
                sr.AwsScanId,
                sr.AwsResourceId
            });

            entity.Property(sr => sr.AwsScanId)
                .HasColumnName("aws_scan_id");

            entity.Property(sr => sr.AwsResourceId)
                .HasColumnName("aws_resource_id");

            entity.Property(sr => sr.ObservedConfiguration)
                .HasColumnName("observed_configuration")
                .HasColumnType("jsonb")
                .IsRequired();

            entity.HasOne(sr => sr.AwsScan)
                .WithMany(s => s.ScanResources)
                .HasForeignKey(sr => sr.AwsScanId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(sr => sr.AwsResource)
                .WithMany(r => r.ScanResources)
                .HasForeignKey(sr => sr.AwsResourceId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(sr => sr.AwsResourceId);
        });

        modelBuilder.Entity<SecurityFinding>(entity =>
        {
            entity.ToTable("security_findings", table =>
            {
                table.HasCheckConstraint(
                    "ck_security_findings_source_consistency",
                    """
                    (source = 'ThreatIntelligence'
                        AND aws_scan_id IS NULL
                        AND aws_resource_id IS NULL)
                    OR
                    (source = 'AwsSecurityScan'
                        AND aws_scan_id IS NOT NULL)
                    """);
            });

            entity.HasKey(f => f.Id);

            entity.Property(f => f.Id)
                .HasColumnName("id");

            entity.Property(f => f.Source)
                .HasColumnName("source")
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(f => f.Category)
                .HasColumnName("category")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(f => f.CheckId)
                .HasColumnName("check_id")
                .HasMaxLength(100);

            entity.Property(f => f.Title)
                .HasColumnName("title")
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(f => f.Description)
                .HasColumnName("description")
                .IsRequired();

            entity.Property(f => f.Severity)
                .HasColumnName("severity")
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(f => f.Status)
                .HasColumnName("status")
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(f => f.Evidence)
                .HasColumnName("evidence")
                .HasColumnType("jsonb")
                .IsRequired();

            entity.Property(f => f.Remediation)
                .HasColumnName("remediation");

            entity.Property(f => f.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();

            entity.Property(f => f.UpdatedAt)
                .HasColumnName("updated_at")
                .IsRequired();

            entity.Property(f => f.ResolvedAt)
                .HasColumnName("resolved_at");

            entity.Property(f => f.AwsScanId)
                .HasColumnName("aws_scan_id");

            entity.Property(f => f.AwsResourceId)
                .HasColumnName("aws_resource_id");

            // Optional relationship to an AWS scan.
            entity.HasOne(f => f.AwsScan)
                .WithMany()
                .HasForeignKey(f => f.AwsScanId)
                .OnDelete(DeleteBehavior.Restrict);

            // Optional relationship to an AWS resource.
            entity.HasOne(f => f.AwsResource)
                .WithMany()
                .HasForeignKey(f => f.AwsResourceId)
                .OnDelete(DeleteBehavior.Restrict);

            // Ensures the AWS resource was observed during the referenced scan.
            entity.HasOne(f => f.AwsScanResource)
                .WithMany()
                .HasForeignKey(f => new
                {
                    f.AwsScanId,
                    f.AwsResourceId
                })
                .HasPrincipalKey(sr => new
                {
                    sr.AwsScanId,
                    sr.AwsResourceId
                })
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes for common finding queries.
            entity.HasIndex(f => f.Source);

            entity.HasIndex(f => f.Severity);

            entity.HasIndex(f => f.Status);

            entity.HasIndex(f => f.CreatedAt);

            entity.HasIndex(f => f.AwsScanId);

            entity.HasIndex(f => f.AwsResourceId);
        });

        modelBuilder.Entity<FindingEvent>(entity =>
        {
            entity.ToTable("finding_events");

            entity.HasKey(fe => new
            {
                fe.FindingId,
                fe.SecurityEventId
            });

            entity.Property(fe => fe.FindingId)
                .HasColumnName("finding_id");

            entity.Property(fe => fe.SecurityEventId)
                .HasColumnName("security_event_id");

            entity.HasOne(fe => fe.SecurityFinding)
                .WithMany(f => f.FindingEvents)
                .HasForeignKey(fe => fe.FindingId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(fe => fe.SecurityEvent)
                .WithMany()
                .HasForeignKey(fe => fe.SecurityEventId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(fe => fe.SecurityEventId);
        });
    }
}
