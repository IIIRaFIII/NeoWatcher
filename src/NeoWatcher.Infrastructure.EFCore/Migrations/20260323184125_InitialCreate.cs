using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NeoWatcher.Infrastructure.EFCore.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "near_earth_objects",
                columns: table => new
                {
                    id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    close_approach_date = table.Column<DateTime>(type: "date", nullable: false),
                    estimated_diameter_min_m = table.Column<double>(type: "double precision", precision: 18, scale: 6, nullable: false),
                    estimated_diameter_max_m = table.Column<double>(type: "double precision", precision: 18, scale: 6, nullable: false),
                    is_potentially_hazardous = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    relative_velocity_kmh = table.Column<double>(type: "double precision", precision: 18, scale: 2, nullable: false),
                    miss_distance_km = table.Column<double>(type: "double precision", precision: 18, scale: 6, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_near_earth_objects", x => x.id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "near_earth_objects");
        }
    }
}
