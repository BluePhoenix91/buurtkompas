using NetTopologySuite.Geometries;

namespace Pipeline.Core.Entities.Gis;

/// <summary>
/// A Statbel statistical sector, the smallest area Statbel publishes for.
/// Filled by import-boundaries.
/// </summary>
public class StatisticalSector
{
    /// <summary>
    /// URL slug, e.g. "gent-binnenstad-44021a001". Primary key.
    /// </summary>
    public required string Id { get; set; }

    /// <summary>
    /// Sector name.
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
    /// Full 9-character sector code, e.g. "44021A001".
    /// </summary>
    public string? NisCode { get; set; }

    /// <summary>
    /// The neighborhood this sector belongs to.
    /// </summary>
    public string? NeighborhoodId { get; set; }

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
