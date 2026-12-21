using Microsoft.Extensions.Logging;
using Npgsql;
using NpgsqlTypes;
using Pipeline.Core.Entities.Gis;

namespace Pipeline.Core.Services.PoiImport;

/// <summary>
/// Repository for POI staging table operations.
/// Handles staging table creation, bulk insert, and replacing gis.pois.
/// The gis tables themselves are created by EF Core migrations.
/// </summary>
public interface IPoiStagingRepository
{
    /// <summary>
    /// Gets current POI counts by category from the production table.
    /// Returns empty dictionary if table doesn't exist.
    /// </summary>
    Task<Dictionary<string, int>> GetCurrentCountsAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Creates the staging table with same structure as pois.
    /// Drops existing staging table if present.
    /// </summary>
    Task CreateStagingTableAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Bulk inserts POI records into staging table using PostgreSQL COPY.
    /// </summary>
    Task BulkInsertAsync(List<PoiRecord> pois, CancellationToken cancellationToken);

    /// <summary>
    /// Replaces the contents of gis.pois with the staging table, in one transaction.
    /// </summary>
    Task ReplacePoisAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Recalculates street, house number, postal code and city of all POIs.
    /// Order of preference: OpenStreetMap, then the address fixes, then the statistical sector (postal code and city).
    /// Can be repeated: it always starts from the raw OpenStreetMap tags.
    /// </summary>
    /// <returns>The number of POIs that changed</returns>
    Task<int> FillAddressesAsync(IReadOnlyCollection<PoiAddressFix> fixes, CancellationToken cancellationToken);
}

public class PoiStagingRepository : IPoiStagingRepository
{
    private readonly NpgsqlDataSource _dataSource;
    private readonly ILogger<PoiStagingRepository> _logger;

    public PoiStagingRepository(string connectionString, ILogger<PoiStagingRepository> logger)
    {
        _logger = logger;

        // Configure data source with NetTopologySuite for geometry support
        var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
        dataSourceBuilder.UseNetTopologySuite();
        _dataSource = dataSourceBuilder.Build();
    }
    /// <summary>
    /// Gets current POI counts by category from the production table.
    /// Returns empty dictionary if table doesn't exist.
    /// </summary>
    public async Task<Dictionary<string, int>> GetCurrentCountsAsync(CancellationToken cancellationToken)
    {
        await using var conn = await _dataSource.OpenConnectionAsync(cancellationToken);
                // Check if table exists first (gracefully handle fresh database)
        await using var checkCmd = new NpgsqlCommand(
            "SELECT EXISTS (SELECT FROM information_schema.tables WHERE table_schema = 'gis' AND table_name = 'pois')",
            conn);
        var tableExists = (bool)(await checkCmd.ExecuteScalarAsync(cancellationToken))!;

        if (!tableExists)
        {
            _logger.LogInformation("pois table does not exist yet - this is a fresh import");
            return new Dictionary<string, int>();
        }

        await using var cmd = new NpgsqlCommand(
            "SELECT category, COUNT(*)::int FROM gis.pois GROUP BY category",
            conn);

        var counts = new Dictionary<string, int>();
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            counts[reader.GetString(0)] = reader.GetInt32(1);
        }

        return counts;
    }

    /// <summary>
    /// Creates the staging table with same structure as pois.
    /// Drops existing staging table if present.
    /// </summary>
    public async Task CreateStagingTableAsync(CancellationToken cancellationToken)
    {
        await using var conn = await _dataSource.OpenConnectionAsync(cancellationToken);
                // Drop existing staging table if it exists
        await using var dropCmd = new NpgsqlCommand("DROP TABLE IF EXISTS gis.pois_staging CASCADE", conn);
        await dropCmd.ExecuteNonQueryAsync(cancellationToken);

        // Create staging table with same structure as pois
        await using var createCmd = new NpgsqlCommand("""
            CREATE TABLE gis.pois_staging (
                id SERIAL PRIMARY KEY,
                osm_id BIGINT,
                name TEXT,
                category VARCHAR(50) NOT NULL,
                subcategory VARCHAR(50),
                domain VARCHAR(50),
                location GEOMETRY(Point, 4326) NOT NULL,
                street TEXT,
                house_number VARCHAR(50),
                postal_code VARCHAR(20),
                city TEXT,
                phone TEXT,
                website TEXT,
                opening_hours TEXT,
                osm_tags JSONB,
                created_at TIMESTAMP DEFAULT NOW(),
                updated_at TIMESTAMP DEFAULT NOW()
            )
            """, conn);
        await createCmd.ExecuteNonQueryAsync(cancellationToken);
    }

    /// <summary>
    /// Bulk inserts POI records into staging table using PostgreSQL COPY.
    /// </summary>
    public async Task BulkInsertAsync(List<PoiRecord> pois, CancellationToken cancellationToken)
    {
        await using var conn = await _dataSource.OpenConnectionAsync(cancellationToken);
                // Use COPY for bulk insert (much faster than individual INSERTs)
        await using var writer = await conn.BeginBinaryImportAsync(
            """
            COPY gis.pois_staging (osm_id, name, category, domain, location, street, house_number, postal_code, city, phone, website, opening_hours, osm_tags)
            FROM STDIN (FORMAT BINARY)
            """,
            cancellationToken);

        foreach (var poi in pois)
        {
            await writer.StartRowAsync(cancellationToken);
            await writer.WriteAsync(poi.OsmId, NpgsqlTypes.NpgsqlDbType.Bigint, cancellationToken);
            await writer.WriteAsync(poi.Name, NpgsqlTypes.NpgsqlDbType.Varchar, cancellationToken);
            await writer.WriteAsync(poi.Category, NpgsqlTypes.NpgsqlDbType.Varchar, cancellationToken);
            await writer.WriteAsync(poi.Domain, NpgsqlTypes.NpgsqlDbType.Varchar, cancellationToken);

            // Write geometry as WKT and let PostGIS convert it
            var point = new NetTopologySuite.Geometries.Point(poi.Lon, poi.Lat) { SRID = 4326 };
            await writer.WriteAsync(point, NpgsqlTypes.NpgsqlDbType.Geometry, cancellationToken);

            await writer.WriteAsync(poi.Street, NpgsqlTypes.NpgsqlDbType.Varchar, cancellationToken);
            await writer.WriteAsync(poi.HouseNumber, NpgsqlTypes.NpgsqlDbType.Varchar, cancellationToken);
            await writer.WriteAsync(poi.PostalCode, NpgsqlTypes.NpgsqlDbType.Varchar, cancellationToken);
            await writer.WriteAsync(poi.City, NpgsqlTypes.NpgsqlDbType.Varchar, cancellationToken);
            await writer.WriteAsync(poi.Phone, NpgsqlTypes.NpgsqlDbType.Varchar, cancellationToken);
            await writer.WriteAsync(poi.Website, NpgsqlTypes.NpgsqlDbType.Varchar, cancellationToken);
            await writer.WriteAsync(poi.OpeningHours, NpgsqlTypes.NpgsqlDbType.Varchar, cancellationToken);
            await writer.WriteAsync(poi.OsmTags, NpgsqlTypes.NpgsqlDbType.Jsonb, cancellationToken);
        }

        await writer.CompleteAsync(cancellationToken);
    }

    /// <summary>
    /// Replaces the contents of gis.pois with the staging table, in one transaction.
    /// </summary>
    public async Task ReplacePoisAsync(CancellationToken cancellationToken)
    {
        await using var conn = await _dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await conn.BeginTransactionAsync(cancellationToken);

        try
        {
            // Keep the table itself: dropping it would take the materialized views with it.
            await using var replaceCmd = new NpgsqlCommand("""
                TRUNCATE gis.pois RESTART IDENTITY;

                INSERT INTO gis.pois (osm_id, name, category, domain, location, street, house_number, postal_code, city, phone, website, opening_hours, osm_tags)
                SELECT osm_id, name, category, domain, location, street, house_number, postal_code, city, phone, website, opening_hours, osm_tags
                FROM gis.pois_staging
                ORDER BY id;

                DROP TABLE gis.pois_staging;
                """, conn, transaction);
            replaceCmd.CommandTimeout = 300;
            await replaceCmd.ExecuteNonQueryAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            _logger.LogInformation("Replaced gis.pois with the imported POIs");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Replacing gis.pois failed, rolling back");
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<int> FillAddressesAsync(IReadOnlyCollection<PoiAddressFix> fixes, CancellationToken cancellationToken)
    {
        await using var conn = await _dataSource.OpenConnectionAsync(cancellationToken);

        // Rolls back on dispose when anything below fails
        await using var transaction = await conn.BeginTransactionAsync(cancellationToken);

        await using var truncateCmd = new NpgsqlCommand("TRUNCATE gis.poi_address_fixes", conn, transaction);
        await truncateCmd.ExecuteNonQueryAsync(cancellationToken);

        {
            await using var writer = await conn.BeginBinaryImportAsync(
                "COPY gis.poi_address_fixes (osm_id, street, house_number, postal_code, city, source) FROM STDIN (FORMAT BINARY)",
                cancellationToken);

            foreach (var fix in fixes)
            {
                await writer.StartRowAsync(cancellationToken);
                await writer.WriteAsync(fix.OsmId, NpgsqlDbType.Bigint, cancellationToken);
                await writer.WriteAsync(fix.Street, NpgsqlDbType.Text, cancellationToken);
                await writer.WriteAsync(fix.HouseNumber, NpgsqlDbType.Varchar, cancellationToken);
                await writer.WriteAsync(fix.PostalCode, NpgsqlDbType.Varchar, cancellationToken);
                await writer.WriteAsync(fix.City, NpgsqlDbType.Text, cancellationToken);
                await writer.WriteAsync(fix.Source.ToString(), NpgsqlDbType.Varchar, cancellationToken);
            }

            await writer.CompleteAsync(cancellationToken);
        }

        // - A house number from a fix only goes with the street from that same fix.
        // - A sector with several postal codes gives none: we cannot tell which one the POI has.
        await using var fillCmd = new NpgsqlCommand("""
            WITH osm AS (
                SELECT
                    id, osm_id, category, location,
                    osm_tags->>'addr:street' AS street,
                    osm_tags->>'addr:housenumber' AS house_number,
                    osm_tags->>'addr:postcode' AS postal_code,
                    osm_tags->>'addr:city' AS city
                FROM gis.pois
            ),
            filled AS (
                SELECT
                    osm.id,
                    COALESCE(osm.street, fix.street) AS street,
                    COALESCE(osm.house_number,
                        CASE WHEN osm.street IS NULL OR osm.street = fix.street THEN fix.house_number END) AS house_number,
                    COALESCE(osm.postal_code, fix.postal_code, sector.postal_code) AS postal_code,
                    COALESCE(osm.city, fix.city, sector.city) AS city
                FROM osm
                LEFT JOIN gis.poi_address_fixes fix
                    ON fix.osm_id = osm.osm_id AND osm.category IN ('vet', 'pet_store')
                LEFT JOIN LATERAL (
                    SELECT
                        s.city,
                        (SELECT MIN(pc.postal_code) FROM gis.sector_postal_codes pc
                         WHERE pc.nis_code = s.nis_code HAVING COUNT(*) = 1) AS postal_code
                    FROM gis.statistical_sectors s
                    WHERE ST_Covers(s.boundary, osm.location)
                    ORDER BY s.id
                    LIMIT 1
                ) sector ON true
            )
            UPDATE gis.pois p
            SET street = f.street,
                house_number = f.house_number,
                postal_code = f.postal_code,
                city = f.city,
                updated_at = NOW()
            FROM filled f
            WHERE f.id = p.id
              AND (p.street, p.house_number, p.postal_code, p.city)
                  IS DISTINCT FROM (f.street, f.house_number, f.postal_code, f.city)
            """, conn, transaction);
        fillCmd.CommandTimeout = 300;
        var updated = await fillCmd.ExecuteNonQueryAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        _logger.LogInformation("Filled in addresses: {Updated} POIs changed", updated);
        return updated;
    }
}
