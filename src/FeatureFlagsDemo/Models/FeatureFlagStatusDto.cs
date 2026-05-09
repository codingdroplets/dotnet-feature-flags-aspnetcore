namespace FeatureFlagsDemo.Models;

/// <summary>
/// Represents the on/off state of a feature flag.
/// </summary>
public sealed record FeatureFlagStatusDto(string Flag, bool Enabled);
