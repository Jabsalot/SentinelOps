using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SentinelOps.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "aws_resources",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    aws_account_id = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    region = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    resource_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    resource_identifier = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_aws_resources", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "aws_scans",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    aws_account_id = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    regions = table.Column<string>(type: "jsonb", nullable: false),
                    started_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    completed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_aws_scans", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "indicators",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    value = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false),
                    first_seen_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    last_seen_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_indicators", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "security_events",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    external_event_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    event_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ingested_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    original_payload = table.Column<string>(type: "jsonb", nullable: false),
                    processing_status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    risk_score = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_security_events", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "aws_scan_resources",
                columns: table => new
                {
                    aws_scan_id = table.Column<Guid>(type: "uuid", nullable: false),
                    aws_resource_id = table.Column<Guid>(type: "uuid", nullable: false),
                    observed_configuration = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_aws_scan_resources", x => new { x.aws_scan_id, x.aws_resource_id });
                    table.ForeignKey(
                        name: "FK_aws_scan_resources_aws_resources_aws_resource_id",
                        column: x => x.aws_resource_id,
                        principalTable: "aws_resources",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_aws_scan_resources_aws_scans_aws_scan_id",
                        column: x => x.aws_scan_id,
                        principalTable: "aws_scans",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "enrichment_results",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    indicator_id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    lookup_status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    retrieved_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    result_data = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_enrichment_results", x => x.id);
                    table.ForeignKey(
                        name: "FK_enrichment_results_indicators_indicator_id",
                        column: x => x.indicator_id,
                        principalTable: "indicators",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "event_indicators",
                columns: table => new
                {
                    security_event_id = table.Column<Guid>(type: "uuid", nullable: false),
                    indicator_id = table.Column<Guid>(type: "uuid", nullable: false),
                    field_name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_event_indicators", x => new { x.security_event_id, x.indicator_id });
                    table.ForeignKey(
                        name: "FK_event_indicators_indicators_indicator_id",
                        column: x => x.indicator_id,
                        principalTable: "indicators",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_event_indicators_security_events_security_event_id",
                        column: x => x.security_event_id,
                        principalTable: "security_events",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "security_findings",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    source = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    category = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    check_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    title = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    description = table.Column<string>(type: "text", nullable: false),
                    severity = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    evidence = table.Column<string>(type: "jsonb", nullable: false),
                    remediation = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    resolved_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    aws_scan_id = table.Column<Guid>(type: "uuid", nullable: true),
                    aws_resource_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_security_findings", x => x.id);
                    table.CheckConstraint("ck_security_findings_source_consistency", "(source = 'ThreatIntelligence'\r\n    AND aws_scan_id IS NULL\r\n    AND aws_resource_id IS NULL)\r\nOR\r\n(source = 'AwsSecurityScan'\r\n    AND aws_scan_id IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_security_findings_aws_resources_aws_resource_id",
                        column: x => x.aws_resource_id,
                        principalTable: "aws_resources",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_security_findings_aws_scan_resources_aws_scan_id_aws_resour~",
                        columns: x => new { x.aws_scan_id, x.aws_resource_id },
                        principalTable: "aws_scan_resources",
                        principalColumns: new[] { "aws_scan_id", "aws_resource_id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_security_findings_aws_scans_aws_scan_id",
                        column: x => x.aws_scan_id,
                        principalTable: "aws_scans",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "finding_events",
                columns: table => new
                {
                    finding_id = table.Column<Guid>(type: "uuid", nullable: false),
                    security_event_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_finding_events", x => new { x.finding_id, x.security_event_id });
                    table.ForeignKey(
                        name: "FK_finding_events_security_events_security_event_id",
                        column: x => x.security_event_id,
                        principalTable: "security_events",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_finding_events_security_findings_finding_id",
                        column: x => x.finding_id,
                        principalTable: "security_findings",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_aws_resources_aws_account_id_region_resource_type_resource_~",
                table: "aws_resources",
                columns: new[] { "aws_account_id", "region", "resource_type", "resource_identifier" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_aws_scan_resources_aws_resource_id",
                table: "aws_scan_resources",
                column: "aws_resource_id");

            migrationBuilder.CreateIndex(
                name: "IX_aws_scans_aws_account_id",
                table: "aws_scans",
                column: "aws_account_id");

            migrationBuilder.CreateIndex(
                name: "IX_aws_scans_aws_account_id_started_at",
                table: "aws_scans",
                columns: new[] { "aws_account_id", "started_at" });

            migrationBuilder.CreateIndex(
                name: "IX_enrichment_results_indicator_id",
                table: "enrichment_results",
                column: "indicator_id");

            migrationBuilder.CreateIndex(
                name: "IX_enrichment_results_provider_name_retrieved_at",
                table: "enrichment_results",
                columns: new[] { "provider_name", "retrieved_at" });

            migrationBuilder.CreateIndex(
                name: "IX_event_indicators_indicator_id",
                table: "event_indicators",
                column: "indicator_id");

            migrationBuilder.CreateIndex(
                name: "IX_finding_events_security_event_id",
                table: "finding_events",
                column: "security_event_id");

            migrationBuilder.CreateIndex(
                name: "IX_indicators_type_value",
                table: "indicators",
                columns: new[] { "type", "value" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_security_events_ingested_at",
                table: "security_events",
                column: "ingested_at");

            migrationBuilder.CreateIndex(
                name: "IX_security_events_occurred_at",
                table: "security_events",
                column: "occurred_at");

            migrationBuilder.CreateIndex(
                name: "IX_security_events_processing_status",
                table: "security_events",
                column: "processing_status");

            migrationBuilder.CreateIndex(
                name: "IX_security_findings_aws_resource_id",
                table: "security_findings",
                column: "aws_resource_id");

            migrationBuilder.CreateIndex(
                name: "IX_security_findings_aws_scan_id",
                table: "security_findings",
                column: "aws_scan_id");

            migrationBuilder.CreateIndex(
                name: "IX_security_findings_aws_scan_id_aws_resource_id",
                table: "security_findings",
                columns: new[] { "aws_scan_id", "aws_resource_id" });

            migrationBuilder.CreateIndex(
                name: "IX_security_findings_created_at",
                table: "security_findings",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "IX_security_findings_severity",
                table: "security_findings",
                column: "severity");

            migrationBuilder.CreateIndex(
                name: "IX_security_findings_source",
                table: "security_findings",
                column: "source");

            migrationBuilder.CreateIndex(
                name: "IX_security_findings_status",
                table: "security_findings",
                column: "status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "enrichment_results");

            migrationBuilder.DropTable(
                name: "event_indicators");

            migrationBuilder.DropTable(
                name: "finding_events");

            migrationBuilder.DropTable(
                name: "indicators");

            migrationBuilder.DropTable(
                name: "security_events");

            migrationBuilder.DropTable(
                name: "security_findings");

            migrationBuilder.DropTable(
                name: "aws_scan_resources");

            migrationBuilder.DropTable(
                name: "aws_resources");

            migrationBuilder.DropTable(
                name: "aws_scans");
        }
    }
}
