using FeatureFlagsDemo.Controllers;
using FeatureFlagsDemo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.FeatureManagement;
using Moq;
using Xunit;

namespace FeatureFlagsDemo.Tests;

/// <summary>
/// Unit tests for <see cref="SearchController" />.
/// </summary>
public sealed class SearchControllerTests
{
    private static SearchController CreateController(bool betaSearchEnabled)
    {
        var mockFm = new Mock<IFeatureManager>();
        mockFm
            .Setup(fm => fm.IsEnabledAsync(FeatureFlags.BetaSearch))
            .ReturnsAsync(betaSearchEnabled);
        return new SearchController(mockFm.Object);
    }

    [Fact]
    public async Task Search_Returns400_WhenQueryIsEmpty()
    {
        var controller = CreateController(betaSearchEnabled: false);
        var result = await controller.Search(string.Empty);
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Search_UsesStableEngine_WhenFlagOff()
    {
        var controller = CreateController(betaSearchEnabled: false);
        var result = await controller.Search("widgets");

        var ok = Assert.IsType<OkObjectResult>(result);
        var dto = Assert.IsType<SearchResultDto>(ok.Value);
        Assert.Equal("StableEngine-v1", dto.Engine);
    }

    [Fact]
    public async Task Search_UsesBetaEngine_WhenFlagOn()
    {
        var controller = CreateController(betaSearchEnabled: true);
        var result = await controller.Search("widgets");

        var ok = Assert.IsType<OkObjectResult>(result);
        var dto = Assert.IsType<SearchResultDto>(ok.Value);
        Assert.Equal("BetaEngine-v2", dto.Engine);
    }

    [Fact]
    public async Task Search_Returns_NonEmpty_Results()
    {
        var controller = CreateController(betaSearchEnabled: false);
        var result = await controller.Search("gadgets");

        var ok = Assert.IsType<OkObjectResult>(result);
        var dto = Assert.IsType<SearchResultDto>(ok.Value);
        Assert.NotEmpty(dto.Results);
    }

    [Fact]
    public async Task Search_Query_Is_Echoed_In_Response()
    {
        const string query = "super doohickey";
        var controller = CreateController(betaSearchEnabled: false);
        var result = await controller.Search(query);

        var ok = Assert.IsType<OkObjectResult>(result);
        var dto = Assert.IsType<SearchResultDto>(ok.Value);
        Assert.Equal(query, dto.Query);
    }
}
