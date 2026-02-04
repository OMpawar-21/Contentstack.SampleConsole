using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace Contentstack.SampleConsole.Helpers;

/// <summary>
/// Helper class for extracting values from dynamic objects (JObject or dictionary).
/// </summary>
public static class ObjectHelper
{
    /// <summary>
    /// Reads a string value from an item that may be a JObject (deserialized JSON) or dictionary.
    /// </summary>
    /// <param name="item">The item to read from (can be JObject or IDictionary).</param>
    /// <param name="key">The key to look up.</param>
    /// <returns>The string value, or empty string if not found.</returns>
    public static string GetString(object? item, string key)
    {
        if (item == null || string.IsNullOrWhiteSpace(key))
            return string.Empty;

        // Try JObject first
        if (item is JObject jo && jo[key] != null)
            return jo[key]?.ToString() ?? string.Empty;

        // Try dictionary
        if (item is IDictionary<string, object> dict && dict.TryGetValue(key, out var value) && value != null)
            return value.ToString() ?? string.Empty;

        return string.Empty;
    }
}
