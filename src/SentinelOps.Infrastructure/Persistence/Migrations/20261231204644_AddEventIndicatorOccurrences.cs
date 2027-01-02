using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SentinelOps.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddEventIndicatorOccurrences : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "field_name",
                table: "event_indicators");

            migrationBuilder.CreateTable(
                name: "event_indicator_occurrences",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    security_event_id = table.Column<Guid>(type: "uuid", nullable: false),
                    indicator_id = table.Column<Guid>(type: "uuid", nullable: false),
                    field_name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_event_indicator_occurrences", x => x.id);
                    table.ForeignKey(
                        name: "FK_event_indicator_occurrences_event_indicators_security_event~",
                        columns: x => new { x.security_event_id, x.indicator_id },
                        principalTable: "event_indicators",
                        principalColumns: new[] { "security_event_id", "indicator_id" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_event_indicator_occurrences_security_event_id_indicator_id",
                table: "event_indicator_occurrences",
                columns: new[] { "security_event_id", "indicator_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "event_indicator_occurrences");

            migrationBuilder.AddColumn<string>(
                name: "field_name",
                table: "event_indicators",
                type: "character varying(128)",
                maxLength: 128,
                nullable: false,
                defaultValue: "");
        }
    }
}
