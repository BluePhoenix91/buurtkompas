using NetTopologySuite.Geometries;

namespace Pipeline.Core.Entities.Gis;

/// <summary>
/// A point of interest from OpenStreetMap (vet, park, supermarket, ...).
/// Filled by import-osm.
/// </summary>
public class Poi
{
    /// <summary>
    /// Database-generated ID. Changes on every import.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// OpenStreetMap element ID.
    /// </summary>
    public long? OsmId { get; set; }

    /// <summary>
    /// Name from OpenStreetMap, null when the element has none.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Category, e.g. "vet", "pet_store", "dog_park". See OverpassToPoisConverter.
    /// </summary>
    public required string Category { get; set; }

    /// <summary>
    /// More specific type.
    /// </summary>
    public string? Subcategory { get; set; }

    /// <summary>
    /// Group of categories, e.g. "pets", "transport".
    /// </summary>
    public string? Domain { get; set; }

    /// <summary>
    /// Location (WGS84).
    /// </summary>
    public required Point Location { get; set; }

    /// <summary>
    /// Street name.
    /// </summary>
    public string? Street { get; set; }

    /// <summary>
    /// House number, can be a range.
    /// </summary>
    public string? HouseNumber { get; set; }

    /// <summary>
    /// Postal code, can hold several separated by a semicolon.
    /// </summary>
    public string? PostalCode { get; set; }

    /// <summary>
    /// City from the OpenStreetMap address.
    /// </summary>
    public string? City { get; set; }

    /// <summary>
    /// Phone number.
    /// </summary>
    public string? Phone { get; set; }

    /// <summary>
    /// Website.
    /// </summary>
    public string? Website { get; set; }

    /// <summary>
    /// Opening hours in OpenStreetMap notation.
    /// </summary>
    public string? OpeningHours { get; set; }

    /// <summary>
    /// All raw OpenStreetMap tags as JSON.
    /// </summary>
    public string? OsmTags { get; set; }

    /// <summary>
    /// When the row was created.
    /// </summary>
    public DateTime? CreatedAt { get; set; }

    /// <summary>
    /// When the row was last updated.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
}
