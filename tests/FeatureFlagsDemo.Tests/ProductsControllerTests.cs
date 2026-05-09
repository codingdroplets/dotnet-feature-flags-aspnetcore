using FeatureFlagsDemo.Controllers;
using FeatureFlagsDemo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.FeatureManagement;
using Moq;
using Xunit;

namespace FeatureFlagsDemo.Tests;

/// <summary>
/// Unit tests for <see cref="ProductsController" />.
/// </summary>
public sealed class ProductsControllerTests
{
    private static ProductsController CreateController(bool newPricingEnabled)
    {
        var mockFm = new Mock<IFeatureManager>();
        mockFm
            .Setup(fm => fm.IsEnabledAsync(FeatureFlags.NewPricingEngine))
            .ReturnsAsync(newPricingEnabled);
        return new ProductsController(mockFm.Object);
    }

    // ─── GetAll ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAll_Returns200_WithLegacyPricing_WhenFlagOff()
    {
        var controller = CreateController(newPricingEnabled: false);

        var result = await controller.GetAll();

        var ok = Assert.IsType<OkObjectResult>(result);
        var products = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(ok.Value);
        Assert.All(products, p =>
        {
            Assert.Equal(p.BasePrice, p.FinalPrice);
            Assert.Equal("LegacyPricingEngine", p.PricingEngine);
        });
    }

    [Fact]
    public async Task GetAll_Returns200_WithNewPricing_WhenFlagOn()
    {
        var controller = CreateController(newPricingEnabled: true);

        var result = await controller.GetAll();

        var ok = Assert.IsType<OkObjectResult>(result);
        var products = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(ok.Value).ToList();
        Assert.NotEmpty(products);
        Assert.All(products, p =>
        {
            Assert.True(p.FinalPrice < p.BasePrice,
                $"Expected discount; got BasePrice={p.BasePrice}, FinalPrice={p.FinalPrice}");
            Assert.Contains("NewPricingEngine", p.PricingEngine);
        });
    }

    [Fact]
    public async Task GetAll_Returns_All_Three_Products()
    {
        var controller = CreateController(newPricingEnabled: false);
        var result = await controller.GetAll();

        var ok = Assert.IsType<OkObjectResult>(result);
        var products = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(ok.Value).ToList();
        Assert.Equal(3, products.Count);
    }

    // ─── GetById ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetById_Returns200_ForExistingProduct()
    {
        var controller = CreateController(newPricingEnabled: false);
        var result = await controller.GetById(1);

        var ok = Assert.IsType<OkObjectResult>(result);
        var product = Assert.IsType<ProductDto>(ok.Value);
        Assert.Equal(1, product.Id);
    }

    [Fact]
    public async Task GetById_Returns404_ForUnknownProduct()
    {
        var controller = CreateController(newPricingEnabled: false);
        var result = await controller.GetById(999);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task GetById_FinalPrice_Is_Discounted_WhenFlagOn()
    {
        var controller = CreateController(newPricingEnabled: true);
        var result = await controller.GetById(1);

        var ok = Assert.IsType<OkObjectResult>(result);
        var product = Assert.IsType<ProductDto>(ok.Value);
        Assert.Equal(Math.Round(product.BasePrice * 0.9m, 2), product.FinalPrice);
    }
}
