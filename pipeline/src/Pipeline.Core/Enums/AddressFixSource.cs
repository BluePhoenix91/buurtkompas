namespace Pipeline.Core.Enums;

/// <summary>
/// Where an address that OpenStreetMap lacks comes from.
/// </summary>
public enum AddressFixSource
{
    Manual,     // Looked up by hand, e.g. on the business's website
    Geocoded    // Nearest address according to Nominatim or the Flemish address register: can be the neighbor's
}
