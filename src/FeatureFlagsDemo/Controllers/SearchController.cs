using FeatureFlagsDemo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.FeatureManagement;

namespace FeatureFlagsDemo.Controllers;

/// <summary>
/// Demonstrates a percentage-based rollout feature flag (<c>BetaSearch</c>).
/// When the flag is on (e.g. 50 % of requests), requests are routed to the beta search
/// engine; otherwise the stable engine handles them.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class SearchController : ControllerBase
{
    private readonly IFeatureManager _featureManager;

    public SearchController(IFeatureManager featureManager)
    {
        _featureManager = featureManager;
    }

    /// <summary>
    /// Searches for products. Routes to the Beta or Stable engine
    /// depending on the <c>BetaSearch</c> feature flag.
    /// </summary>
    /// <param name="q">Search query.</param>
    /// <response code="200">Returns search results.</response>
    /// <response code="400">Query parameter is required.</response>
    [HttpGet]
    [ProducesResponseType(typeof(SearchResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Search([FromQuery] string q)
    {
        if (string.IsNullOrWhiteSpace(q))
            return BadRequest(new { error = "Query parameter 'q' is required." });

        bool useBeta = await _featureManager.IsEnabledAsync(FeatureFlags.BetaSearch);

        SearchResultDto result = useBeta
            ? BetaSearch(q)
            : StableSearch(q);

        return Ok(result);
    }

    // ─── Private engines ─────────────────────────────────────────────────────

    /// <summary>Simulates a beta AI-powered search engine.</summary>
    private static SearchResultDto BetaSearch(string q) =>
        new(q,
            [$"[Beta] Top result for '{q}'", $"[Beta] Related: '{q} tutorial'", $"[Beta] Also try: '{q} examples'"],
            "BetaEngine-v2");

    /// <summary>Simulates the stable production search engine.</summary>
    private static SearchResultDto StableSearch(string q) =>
        new(q,
            [$"Stable result 1 for '{q}'", $"Stable result 2 for '{q}'"],
            "StableEngine-v1");
}
