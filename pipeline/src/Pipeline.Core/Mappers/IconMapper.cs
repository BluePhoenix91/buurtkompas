using Pipeline.Core.Enums;
using Pipeline.Core.Services;

namespace Pipeline.Core.Mappers;

/// <summary>
/// Maps enums to Lucide icon names.
/// </summary>
public static class IconMapper
{
    /// <summary>
    /// Gets the Lucide icon name for a card type.
    /// </summary>
    public static string GetIcon(CardType cardType) => cardType switch
    {
        CardType.DogParks => "dog",
        CardType.Parks => "tree-deciduous",
        CardType.Vets => "stethoscope",
        CardType.PetStores => "bone",
        CardType.Supermarkets => "shopping-cart",
        CardType.Transit => "bus",
        _ => "circle-question-mark"
    };

    /// <summary>
    /// Gets the distance icon for the travel mode.
    /// </summary>
    public static string GetDistanceIcon(TravelMode travelMode) => travelMode switch
    {
        TravelMode.Walking => "person-walking",
        TravelMode.Biking => "bike",
        TravelMode.Car => "car",
        _ => "person-walking"
    };

    /// <summary>
    /// Gets the distance icon (walking by default).
    /// </summary>
    public static string GetDistanceIcon() => "person-walking";
}
