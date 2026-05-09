namespace FeatureFlagsDemo.Services;

/// <summary>
/// New pricing strategy: applies a 10 % loyalty discount to all products.
/// Active when the <c>NewPricingEngine</c> feature flag is ON.
/// </summary>
public sealed class NewPricingService : IPricingService
{
    private const decimal DiscountRate = 0.10m;

    public string EngineName => "NewPricingEngine (10% discount)";

    /// <inheritdoc />
    public decimal Calculate(decimal basePrice) =>
        Math.Round(basePrice * (1 - DiscountRate), 2);
}
