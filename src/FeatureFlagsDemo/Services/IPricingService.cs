namespace FeatureFlagsDemo.Services;

/// <summary>
/// Calculates the final price for a product.
/// </summary>
public interface IPricingService
{
    /// <summary>
    /// Returns the final price for the given base price.
    /// </summary>
    decimal Calculate(decimal basePrice);

    /// <summary>
    /// Human-readable label describing the pricing strategy in use.
    /// </summary>
    string EngineName { get; }
}
