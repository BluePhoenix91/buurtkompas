using NetTopologySuite.Geometries;

namespace Pipeline.Core.Entities.Gis;

/// <summary>
/// A neighborhood (wijk): statistical sectors aggregated on the first 7 characters of their code.
/// Filled by import-boundaries.
/// </summary>
public class Neighborhood
{
    /// <summary>
    /// URL slug, e.g. "gent-binnenstad". Primary key.
    /// </summary>
    public required string Id { get; set; }

    /// <summary>
    /// Display name, e.g. "Binnenstad".
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// Municipality name, e.g. "Gent".
    /// </summary>
    public required string City { get; set; }

    /// <summary>
    /// Province, or the region for Brussels.
    /// </summary>
    public string? Province { get; set; }

    /// <summary>
    /// First 7 characters of the sector code, e.g. "44021A0".
    /// </summary>
    public required string NisCode { get; set; }

    /// <summary>
    /// Municipality code Statbel uses since the 2025 mergers. House prices join on this.
    /// </summary>
    public string? StatbelMunicipalityNis { get; set; }

    /// <summary>
    /// Number of statistical sectors in this neighborhood.
    /// </summary>
    public int? SectorCount { get; set; }

    /// <summary>
    /// Area in square kilometers.
    /// </summary>
    public decimal? AreaKm2 { get; set; }

    /// <summary>
    /// Center point (WGS84).
    /// </summary>
    public Point? Centroid { get; set; }

    /// <summary>
    /// Boundary (WGS84).
    /// </summary>
    public MultiPolygon? Boundary { get; set; }

    /// <summary>
    /// When the row was created.
    /// </summary>
    public DateTime? CreatedAt { get; set; }

    /// <summary>
    /// When the row was last updated.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
}
