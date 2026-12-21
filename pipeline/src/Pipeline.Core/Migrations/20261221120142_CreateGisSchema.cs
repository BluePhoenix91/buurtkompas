using System;
using Microsoft.EntityFrameworkCore.Migrations;
using NetTopologySuite.Geometries;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Pipeline.Core.Migrations
{
    /// <inheritdoc />
    public partial class CreateGisSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "gis");

            migrationBuilder.CreateTable(
                name: "neighborhoods",
                schema: "gis",
                columns: table => new
                {
                    id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    city = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    province = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    nis_code = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    statbel_municipality_nis = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    sector_count = table.Column<int>(type: "integer", nullable: true),
                    area_km2 = table.Column<decimal>(type: "numeric(10,4)", precision: 10, scale: 4, nullable: true),
                    centroid = table.Column<Point>(type: "geometry(Point,4326)", nullable: true),
                    boundary = table.Column<MultiPolygon>(type: "geometry(MultiPolygon,4326)", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_neighborhoods", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "pois",
                schema: "gis",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    osm_id = table.Column<long>(type: "bigint", nullable: true),
                    name = table.Column<string>(type: "text", nullable: true),
                    category = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    subcategory = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    domain = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    location = table.Column<Point>(type: "geometry(Point,4326)", nullable: false),
                    street = table.Column<string>(type: "text", nullable: true),
                    house_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    postal_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    city = table.Column<string>(type: "text", nullable: true),
                    phone = table.Column<string>(type: "text", nullable: true),
                    website = table.Column<string>(type: "text", nullable: true),
                    opening_hours = table.Column<string>(type: "text", nullable: true),
                    osm_tags = table.Column<string>(type: "jsonb", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pois", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "neighborhood_statistics",
                schema: "gis",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    neighborhood_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    year = table.Column<int>(type: "integer", nullable: false),
                    median_house_price = table.Column<int>(type: "integer", nullable: true),
                    price_per_sqm = table.Column<int>(type: "integer", nullable: true),
                    available_homes = table.Column<int>(type: "integer", nullable: true),
                    population = table.Column<int>(type: "integer", nullable: true),
                    population_density = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    avg_age = table.Column<decimal>(type: "numeric(4,1)", precision: 4, scale: 1, nullable: true),
                    median_income = table.Column<int>(type: "integer", nullable: true),
                    green_space_pct = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_neighborhood_statistics", x => x.id);
                    table.ForeignKey(
                        name: "fk_neighborhood_statistics_neighborhood",
                        column: x => x.neighborhood_id,
                        principalSchema: "gis",
                        principalTable: "neighborhoods",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "statistical_sectors",
                schema: "gis",
                columns: table => new
                {
                    id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    city = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    province = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    nis_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    neighborhood_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    area_km2 = table.Column<decimal>(type: "numeric(10,4)", precision: 10, scale: 4, nullable: true),
                    centroid = table.Column<Point>(type: "geometry(Point,4326)", nullable: true),
                    boundary = table.Column<MultiPolygon>(type: "geometry(MultiPolygon,4326)", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_statistical_sectors", x => x.id);
                    table.ForeignKey(
                        name: "fk_statistical_sectors_neighborhood",
                        column: x => x.neighborhood_id,
                        principalSchema: "gis",
                        principalTable: "neighborhoods",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "idx_stats_neighborhood_year",
                schema: "gis",
                table: "neighborhood_statistics",
                columns: new[] { "neighborhood_id", "year" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_stats_year",
                schema: "gis",
                table: "neighborhood_statistics",
                column: "year");

            migrationBuilder.CreateIndex(
                name: "idx_neighborhoods_boundary",
                schema: "gis",
                table: "neighborhoods",
                column: "boundary")
                .Annotation("Npgsql:IndexMethod", "gist");

            migrationBuilder.CreateIndex(
                name: "idx_neighborhoods_centroid",
                schema: "gis",
                table: "neighborhoods",
                column: "centroid")
                .Annotation("Npgsql:IndexMethod", "gist");

            migrationBuilder.CreateIndex(
                name: "idx_neighborhoods_city",
                schema: "gis",
                table: "neighborhoods",
                column: "city");

            migrationBuilder.CreateIndex(
                name: "idx_neighborhoods_nis_code",
                schema: "gis",
                table: "neighborhoods",
                column: "nis_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_neighborhoods_statbel_municipality",
                schema: "gis",
                table: "neighborhoods",
                column: "statbel_municipality_nis");

            migrationBuilder.CreateIndex(
                name: "idx_pois_category",
                schema: "gis",
                table: "pois",
                column: "category");

            migrationBuilder.CreateIndex(
                name: "idx_pois_city",
                schema: "gis",
                table: "pois",
                column: "city");

            migrationBuilder.CreateIndex(
                name: "idx_pois_domain",
                schema: "gis",
                table: "pois",
                column: "domain");

            migrationBuilder.CreateIndex(
                name: "idx_pois_location",
                schema: "gis",
                table: "pois",
                column: "location")
                .Annotation("Npgsql:IndexMethod", "gist");

            migrationBuilder.CreateIndex(
                name: "idx_statistical_sectors_boundary",
                schema: "gis",
                table: "statistical_sectors",
                column: "boundary")
                .Annotation("Npgsql:IndexMethod", "gist");

            migrationBuilder.CreateIndex(
                name: "idx_statistical_sectors_centroid",
                schema: "gis",
                table: "statistical_sectors",
                column: "centroid")
                .Annotation("Npgsql:IndexMethod", "gist");

            migrationBuilder.CreateIndex(
                name: "idx_statistical_sectors_city",
                schema: "gis",
                table: "statistical_sectors",
                column: "city");

            migrationBuilder.CreateIndex(
                name: "idx_statistical_sectors_neighborhood",
                schema: "gis",
                table: "statistical_sectors",
                column: "neighborhood_id");

            // Everything below is written by hand: EF Core cannot generate it from the model.

            // GisRepository and the agents' queries use table names without a schema.
            // Applies to new connections only.
            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    EXECUTE format('ALTER DATABASE %I SET search_path = gis, content, public', current_database());
                END
                $$;
                """);

            // Lets the views find the nearest POI in meters. On plain lon/lat geometry, <-> compares
            // degrees, and at this latitude a degree east is much shorter than a degree north.
            migrationBuilder.Sql("""
                CREATE INDEX idx_pois_location_geography ON gis.pois USING GIST ((location::geography));
                """);

            // One row per neighborhood and category, also when the count is 0.
            // Created with data (instant on empty tables) because refresh-views uses CONCURRENTLY,
            // which PostgreSQL refuses on a view created WITH NO DATA.
            migrationBuilder.Sql("""
                CREATE MATERIALIZED VIEW gis.mv_neighborhood_poi_counts AS
                WITH categories AS (
                    SELECT DISTINCT category FROM gis.pois
                ),
                inside AS (
                    SELECT n.id AS neighborhood_id, p.category, COUNT(*)::int AS poi_count
                    FROM gis.neighborhoods n
                    JOIN gis.pois p ON ST_Covers(n.boundary, p.location)
                    GROUP BY n.id, p.category
                )
                SELECT
                    n.nis_code,
                    c.category,
                    COALESCE(i.poi_count, 0) AS poi_count,
                    nearest.distance_m AS nearest_distance_m
                FROM gis.neighborhoods n
                CROSS JOIN categories c
                LEFT JOIN inside i ON i.neighborhood_id = n.id AND i.category = c.category
                LEFT JOIN LATERAL (
                    SELECT ST_DistanceSphere(p.location, n.centroid) AS distance_m
                    FROM gis.pois p
                    WHERE p.category = c.category
                    ORDER BY p.location::geography <-> n.centroid::geography
                    LIMIT 1
                ) nearest ON true;

                CREATE UNIQUE INDEX idx_mv_neighborhood_poi_counts
                    ON gis.mv_neighborhood_poi_counts (nis_code, category);
                """);

            // The POI nearest to the neighborhood's centroid, per category. It can lie outside the neighborhood.
            migrationBuilder.Sql("""
                CREATE MATERIALIZED VIEW gis.mv_neighborhood_nearest_pois AS
                SELECT
                    n.nis_code,
                    c.category,
                    nearest.poi_id,
                    nearest.poi_name,
                    nearest.distance_m,
                    nearest.is_inside
                FROM gis.neighborhoods n
                CROSS JOIN (SELECT DISTINCT category FROM gis.pois) c
                CROSS JOIN LATERAL (
                    SELECT
                        p.id AS poi_id,
                        p.name AS poi_name,
                        ST_DistanceSphere(p.location, n.centroid) AS distance_m,
                        ST_Covers(n.boundary, p.location) AS is_inside
                    FROM gis.pois p
                    WHERE p.category = c.category
                    ORDER BY p.location::geography <-> n.centroid::geography
                    LIMIT 1
                ) nearest;

                CREATE UNIQUE INDEX idx_mv_neighborhood_nearest_pois
                    ON gis.mv_neighborhood_nearest_pois (nis_code, category);
                """);

            // Which neighborhood a POI lies in. No row when it lies outside all of them.
            migrationBuilder.Sql("""
                CREATE FUNCTION gis.get_poi_neighborhood(p_poi_id integer)
                RETURNS TABLE (neighborhood_id text, neighborhood_name text)
                LANGUAGE sql STABLE
                SET search_path = gis, public
                AS $$
                    SELECT n.id::text, n.name::text
                    FROM gis.pois p
                    JOIN gis.neighborhoods n ON ST_Covers(n.boundary, p.location)
                    WHERE p.id = p_poi_id
                    ORDER BY n.id
                    LIMIT 1
                $$;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP FUNCTION gis.get_poi_neighborhood(integer);
                DROP MATERIALIZED VIEW gis.mv_neighborhood_nearest_pois;
                DROP MATERIALIZED VIEW gis.mv_neighborhood_poi_counts;

                DO $$
                BEGIN
                    EXECUTE format('ALTER DATABASE %I RESET search_path', current_database());
                END
                $$;
                """);

            migrationBuilder.DropTable(
                name: "neighborhood_statistics",
                schema: "gis");

            migrationBuilder.DropTable(
                name: "pois",
                schema: "gis");

            migrationBuilder.DropTable(
                name: "statistical_sectors",
                schema: "gis");

            migrationBuilder.DropTable(
                name: "neighborhoods",
                schema: "gis");
        }
    }
}
