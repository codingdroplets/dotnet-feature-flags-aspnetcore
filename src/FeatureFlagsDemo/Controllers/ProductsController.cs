using FeatureFlagsDemo.Models;
using FeatureFlagsDemo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.FeatureManagement;

namespace FeatureFlagsDemo.Controllers;

/// <summary>
/// Demonstrates using a feature flag to switch between two pricing strategies at runtime
/// without a redeployment.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class ProductsController : ControllerBase
{
    // In a real app these would come from a database/repository.
    private static readonly IReadOnlyList<(int Id, string Name, decimal BasePrice)> Catalogue =
    [
        (1, "Widget Pro",    99.99m),
        (2, "Gadget Plus",  149.99m),
        (3, "Super Doohickey", 49.99m),
    ];

    private readonly IFeatureManager _featureManager;

    public ProductsController(IFeatureManager featureManager)
    {
        _featureManager = featureManager;
    }

    /// <summary>
    /// Returns all products.
    /// Price calculation uses <c>NewPricingEngine</c> when the flag is enabled,
    /// otherwise falls back to the legacy pricing (no discount).
    /// </summary>
    /// <response code="200">Returns the list of products with calculated prices.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ProductDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        IPricingService pricing = await GetPricingServiceAsync();
        var products = Catalogue.Select(p => ToDto(p, pricing)).ToList();
        return Ok(products);
    }

    /// <summary>
    /// Returns a single product by ID.
    /// Price calculation uses <c>NewPricingEngine</c> when the flag is enabled.
    /// </summary>
    /// <param name="id">Product identifier.</param>
    /// <response code="200">Returns the product with its calculated price.</response>
    /// <response code="404">Product not found.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var product = Catalogue.FirstOrDefault(p => p.Id == id);
        if (product == default)
            return NotFound(new { error = $"Product {id} not found." });

        IPricingService pricing = await GetPricingServiceAsync();
        return Ok(ToDto(product, pricing));
    }

    // ─── Helpers ─────────────────────────────────────────────────────────────

    private async Task<IPricingService> GetPricingServiceAsync()
    {
        bool useNewEngine = await _featureManager.IsEnabledAsync(FeatureFlags.NewPricingEngine);
        return useNewEngine
            ? new NewPricingService()
            : new LegacyPricingService();
    }

    private static ProductDto ToDto(
        (int Id, string Name, decimal BasePrice) p,
        IPricingService pricing) =>
        new(p.Id, p.Name, p.BasePrice, pricing.Calculate(p.BasePrice), pricing.EngineName);
}
