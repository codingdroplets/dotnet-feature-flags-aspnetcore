using FeatureFlagsDemo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.FeatureManagement;

namespace FeatureFlagsDemo.Controllers;

/// <summary>
/// Exposes endpoints to query the current state of feature flags.
/// Useful for dashboards, front-end feature-toggle queries, and debugging.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class FeaturesController : ControllerBase
{
    private readonly IFeatureManager _featureManager;

    public FeaturesController(IFeatureManager featureManager)
    {
        _featureManager = featureManager;
    }

    /// <summary>Gets the enabled/disabled state of all known feature flags.</summary>
    /// <response code="200">Returns a list of feature flag statuses.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<FeatureFlagStatusDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var flags = new[]
        {
            FeatureFlags.NewPricingEngine,
            FeatureFlags.DarkModeSupport,
            FeatureFlags.BetaSearch,
            FeatureFlags.VipDashboard
        };

        var statuses = new List<FeatureFlagStatusDto>();
        foreach (var flag in flags)
        {
            bool enabled = await _featureManager.IsEnabledAsync(flag);
            statuses.Add(new FeatureFlagStatusDto(flag, enabled));
        }

        return Ok(statuses);
    }

    /// <summary>Gets the enabled/disabled state of a single feature flag by name.</summary>
    /// <param name="flagName">Name of the feature flag to query.</param>
    /// <response code="200">Returns the feature flag status.</response>
    /// <response code="404">The feature flag does not exist.</response>
    [HttpGet("{flagName}")]
    [ProducesResponseType(typeof(FeatureFlagStatusDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByName(string flagName)
    {
        var knownFlags = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            FeatureFlags.NewPricingEngine,
            FeatureFlags.DarkModeSupport,
            FeatureFlags.BetaSearch,
            FeatureFlags.VipDashboard
        };

        if (!knownFlags.Contains(flagName))
            return NotFound(new { error = $"Feature flag '{flagName}' not found." });

        bool enabled = await _featureManager.IsEnabledAsync(flagName);
        return Ok(new FeatureFlagStatusDto(flagName, enabled));
    }
}
