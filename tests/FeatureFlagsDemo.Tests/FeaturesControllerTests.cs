using FeatureFlagsDemo.Controllers;
using FeatureFlagsDemo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.FeatureManagement;
using Moq;
using Xunit;

namespace FeatureFlagsDemo.Tests;

/// <summary>
/// Unit tests for <see cref="FeaturesController" />.
/// </summary>
public sealed class FeaturesControllerTests
{
    private static FeaturesController CreateController(
        bool newPricing = false, bool darkMode = false,
        bool betaSearch = false, bool vipDashboard = false)
    {
        var mockFm = new Mock<IFeatureManager>();
        mockFm.Setup(fm => fm.IsEnabledAsync(FeatureFlags.NewPricingEngine)).ReturnsAsync(newPricing);
        mockFm.Setup(fm => fm.IsEnabledAsync(FeatureFlags.DarkModeSupport)).ReturnsAsync(darkMode);
        mockFm.Setup(fm => fm.IsEnabledAsync(FeatureFlags.BetaSearch)).ReturnsAsync(betaSearch);
        mockFm.Setup(fm => fm.IsEnabledAsync(FeatureFlags.VipDashboard)).ReturnsAsync(vipDashboard);
        return new FeaturesController(mockFm.Object);
    }

    [Fact]
    public async Task GetAll_Returns200_With_Four_Flags()
    {
        var controller = CreateController();
        var result = await controller.GetAll();

        var ok = Assert.IsType<OkObjectResult>(result);
        var statuses = Assert.IsAssignableFrom<IEnumerable<FeatureFlagStatusDto>>(ok.Value).ToList();
        Assert.Equal(4, statuses.Count);
    }

    [Fact]
    public async Task GetAll_Reflects_EnabledFlags_Correctly()
    {
        var controller = CreateController(newPricing: true, betaSearch: true);
        var result = await controller.GetAll();

        var ok = Assert.IsType<OkObjectResult>(result);
        var statuses = Assert.IsAssignableFrom<IEnumerable<FeatureFlagStatusDto>>(ok.Value)
            .ToDictionary(s => s.Flag, s => s.Enabled);

        Assert.True(statuses[FeatureFlags.NewPricingEngine]);
        Assert.False(statuses[FeatureFlags.DarkModeSupport]);
        Assert.True(statuses[FeatureFlags.BetaSearch]);
        Assert.False(statuses[FeatureFlags.VipDashboard]);
    }

    [Fact]
    public async Task GetByName_Returns200_ForKnownFlag()
    {
        var controller = CreateController(newPricing: true);
        var result = await controller.GetByName(FeatureFlags.NewPricingEngine);

        var ok = Assert.IsType<OkObjectResult>(result);
        var dto = Assert.IsType<FeatureFlagStatusDto>(ok.Value);
        Assert.Equal(FeatureFlags.NewPricingEngine, dto.Flag);
        Assert.True(dto.Enabled);
    }

    [Fact]
    public async Task GetByName_Returns404_ForUnknownFlag()
    {
        var controller = CreateController();
        var result = await controller.GetByName("NonExistentFlag");
        Assert.IsType<NotFoundObjectResult>(result);
    }
}
