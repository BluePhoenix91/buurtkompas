using Pipeline.Core.Enums;

namespace Pipeline.Core.Entities.Gis;

/// <summary>
/// A postal code that occurs in a statistical sector. A sector can have several.
/// Filled by import-boundaries. The view gis.neighborhood_postal_codes sums them up per neighborhood.
/// </summary>
public class SectorPostalCode
{
    /// <summary>
    /// Full 9-character sector code, e.g. "44021A001".
    /// </summary>
    public required string NisCode { get; set; }

    /// <summary>
    /// Belgian postal code, e.g. "9000".
    /// </summary>
    public required string PostalCode { get; set; }

    /// <summary>
    /// Whether the code comes from the list or from the nearest sector.
    /// </summary>
    public PostalCodeSource Source { get; set; }
}
