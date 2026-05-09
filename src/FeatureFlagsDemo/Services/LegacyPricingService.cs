namespace FeatureFlagsDemo.Services;

/// <summary>
/// Legacy pricing strategy: no discounts applied.
/// Active when the <c>NewPricingEngine</c> feature flag is OFF.
/// </summary>
public sealed class LegacyPricingService : IPricingService
{
    public string EngineName => "LegacyPricingEngine";

    /// <inheritdoc />
    public decimal Calculate(decimal basePrice) => basePrice;
}
