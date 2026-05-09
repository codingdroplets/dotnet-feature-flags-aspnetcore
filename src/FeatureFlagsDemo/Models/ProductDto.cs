namespace FeatureFlagsDemo.Models;

/// <summary>
/// Represents a product returned by the Products API.
/// </summary>
public sealed record ProductDto(
    int Id,
    string Name,
    decimal BasePrice,
    decimal FinalPrice,
    string PricingEngine
);
