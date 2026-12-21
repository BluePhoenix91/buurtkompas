using Pipeline.Core.Enums;

namespace Pipeline.Core.Entities.Gis;

/// <summary>
/// Address of a vet or pet store that has no complete address in OpenStreetMap.
/// Filled from Data/Reference/poi-address-fixes.tsv. Only fills gaps: OpenStreetMap's own address wins.
/// </summary>
public class PoiAddressFix
{
    /// <summary>
    /// OpenStreetMap element ID. Primary key.
    /// </summary>
    public long OsmId { get; set; }

    /// <summary>
    /// Street name.
    /// </summary>
    public string? Street { get; set; }

    /// <summary>
    /// House number, can be a range.
    /// </summary>
    public string? HouseNumber { get; set; }

    /// <summary>
    /// Postal code.
    /// </summary>
    public string? PostalCode { get; set; }

    /// <summary>
    /// City.
    /// </summary>
    public string? City { get; set; }

    /// <summary>
    /// How the address was found.
    /// </summary>
    public AddressFixSource Source { get; set; }
}
