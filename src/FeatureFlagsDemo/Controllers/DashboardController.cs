using Microsoft.AspNetCore.Mvc;
using Microsoft.FeatureManagement;
using Microsoft.FeatureManagement.Mvc;

namespace FeatureFlagsDemo.Controllers;

/// <summary>
/// Demonstrates the <c>[FeatureGate]</c> attribute — a declarative way to guard
/// an entire controller action behind a feature flag.
///
/// When <c>VipDashboard</c> is OFF the framework automatically returns 404.
/// When it is ON the action executes normally.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class DashboardController : ControllerBase
{
    /// <summary>
    /// Returns the VIP dashboard summary.
    /// Only accessible when the <c>VipDashboard</c> feature flag is enabled.
    /// Returns 404 automatically when the flag is disabled.
    /// </summary>
    /// <response code="200">Returns the VIP dashboard data.</response>
    /// <response code="404">Feature flag is disabled — dashboard is unavailable.</response>
    [HttpGet("vip")]
    [FeatureGate(FeatureFlags.VipDashboard)]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetVipDashboard()
    {
        return Ok(new
        {
            Message = "Welcome to the VIP Dashboard!",
            Features = new[]
            {
                "Priority support queue",
                "Advanced analytics",
                "Early access to beta features"
            },
            GeneratedAt = DateTime.UtcNow
        });
    }

    /// <summary>
    /// Returns the standard dashboard summary (always available).
    /// </summary>
    /// <response code="200">Returns the standard dashboard data.</response>
    [HttpGet("standard")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public IActionResult GetStandardDashboard()
    {
        return Ok(new
        {
            Message = "Standard Dashboard",
            Features = new[] { "Basic analytics", "Notifications" },
            GeneratedAt = DateTime.UtcNow
        });
    }
}
