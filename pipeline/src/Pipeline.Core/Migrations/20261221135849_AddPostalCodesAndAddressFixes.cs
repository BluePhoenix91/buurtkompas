using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pipeline.Core.Migrations
{
    /// <inheritdoc />
    public partial class AddPostalCodesAndAddressFixes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "poi_address_fixes",
                schema: "gis",
                columns: table => new
                {
                    osm_id = table.Column<long>(type: "bigint", nullable: false),
                    street = table.Column<string>(type: "text", nullable: true),
                    house_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    postal_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    city = table.Column<string>(type: "text", nullable: true),
                    source = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_poi_address_fixes", x => x.osm_id);
                });

            migrationBuilder.CreateTable(
                name: "sector_postal_codes",
                schema: "gis",
                columns: table => new
                {
                    nis_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    postal_code = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: false),
                    source = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sector_postal_codes", x => new { x.nis_code, x.postal_code });
                });

            // Written by hand: EF Core cannot generate views from the model.
            // Postal codes per neighborhood with the share of its area they cover. is_main marks the largest.
            // The area of a sector with several postal codes is split evenly between them.
            migrationBuilder.Sql("""
                CREATE VIEW gis.neighborhood_postal_codes AS
                WITH areas AS (
                    SELECT s.neighborhood_id, pc.postal_code, SUM(s.area_km2 / pc.codes_in_sector) AS area_km2
                    FROM gis.statistical_sectors s
                    JOIN (
                        SELECT nis_code, postal_code, COUNT(*) OVER (PARTITION BY nis_code) AS codes_in_sector
                        FROM gis.sector_postal_codes
                    ) pc ON pc.nis_code = s.nis_code
                    GROUP BY s.neighborhood_id, pc.postal_code
                )
                SELECT
                    neighborhood_id,
                    postal_code,
                    ROUND(area_km2 / NULLIF(SUM(area_km2) OVER (PARTITION BY neighborhood_id), 0), 3) AS area_share,
                    ROW_NUMBER() OVER (PARTITION BY neighborhood_id ORDER BY area_km2 DESC, postal_code) = 1 AS is_main
                FROM areas;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW gis.neighborhood_postal_codes;");

            migrationBuilder.DropTable(
                name: "poi_address_fixes",
                schema: "gis");

            migrationBuilder.DropTable(
                name: "sector_postal_codes",
                schema: "gis");
        }
    }
}
