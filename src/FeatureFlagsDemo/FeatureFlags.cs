namespace FeatureFlagsDemo;

/// <summary>
/// Centralized constants for all feature flag names.
/// Avoids magic strings scattered across the codebase.
/// </summary>
public static class FeatureFlags
{
    /// <summary>Enable the new product discount pricing logic.</summary>
    public const string NewPricingEngine = "NewPricingEngine";

    /// <summary>Enable the dark-mode preference endpoint.</summary>
    public const string DarkModeSupport = "DarkModeSupport";

    /// <summary>Enable the beta search endpoint (percentage rollout).</summary>
    public const string BetaSearch = "BetaSearch";

    /// <summary>Enable the user-targeted VIP dashboard endpoint.</summary>
    public const string VipDashboard = "VipDashboard";
}
