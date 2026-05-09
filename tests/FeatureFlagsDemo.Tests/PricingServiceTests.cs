using FeatureFlagsDemo.Services;
using Xunit;

namespace FeatureFlagsDemo.Tests;

/// <summary>
/// Unit tests for the two pricing service implementations.
/// </summary>
public sealed class PricingServiceTests
{
    // ─── LegacyPricingService ─────────────────────────────────────────────────

    [Fact]
    public void LegacyPricingService_Returns_BasePrice_Unchanged()
    {
        // Arrange
        var sut = new LegacyPricingService();

        // Act
        decimal result = sut.Calculate(100m);

        // Assert
        Assert.Equal(100m, result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(49.99)]
    [InlineData(999.99)]
    public void LegacyPricingService_Never_Applies_Discount(double basePrice)
    {
        var sut = new LegacyPricingService();
        Assert.Equal((decimal)basePrice, sut.Calculate((decimal)basePrice));
    }

    [Fact]
    public void LegacyPricingService_EngineName_Is_Correct()
    {
        var sut = new LegacyPricingService();
        Assert.Equal("LegacyPricingEngine", sut.EngineName);
    }

    // ─── NewPricingService ────────────────────────────────────────────────────

    [Fact]
    public void NewPricingService_Applies_10_Percent_Discount()
    {
        var sut = new NewPricingService();
        // 100 - 10 % = 90
        Assert.Equal(90m, sut.Calculate(100m));
    }

    [Theory]
    [InlineData(99.99, 89.99)]   // 99.99 * 0.90 = 89.991 → rounds to 89.99
    [InlineData(149.99, 134.99)] // 149.99 * 0.90 = 134.991 → rounds to 134.99
    [InlineData(49.99, 44.99)]   // 49.99 * 0.90 = 44.991 → rounds to 44.99
    public void NewPricingService_Rounds_To_Two_Decimal_Places(
        double basePrice, double expected)
    {
        var sut = new NewPricingService();
        Assert.Equal((decimal)expected, sut.Calculate((decimal)basePrice));
    }

    [Fact]
    public void NewPricingService_EngineName_Is_Correct()
    {
        var sut = new NewPricingService();
        Assert.Equal("NewPricingEngine (10% discount)", sut.EngineName);
    }

    [Fact]
    public void NewPricingService_Price_Is_Always_Less_Than_BasePrice()
    {
        var sut = new NewPricingService();
        decimal basePrice = 200m;
        Assert.True(sut.Calculate(basePrice) < basePrice);
    }
}
