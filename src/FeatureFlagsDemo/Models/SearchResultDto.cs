namespace FeatureFlagsDemo.Models;

/// <summary>
/// Represents a search result with an indication of which search engine handled the request.
/// </summary>
public sealed record SearchResultDto(
    string Query,
    IReadOnlyList<string> Results,
    string Engine
);
