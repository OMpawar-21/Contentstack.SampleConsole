using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Contentstack.SampleConsole.Helpers;

/// <summary>
/// Helper class for JSON serialization and deserialization operations.
/// </summary>
public static class JsonHelper
{
    /// <summary>
    /// Serializes an object to a formatted JSON string.
    /// </summary>
    /// <param name="obj">The object to serialize.</param>
    /// <returns>A formatted JSON string.</returns>
    public static string SerializeObject(object? obj)
    {
        if (obj == null)
            return string.Empty;

        return JsonConvert.SerializeObject(obj, Formatting.Indented);
    }

    /// <summary>
    /// Deserializes a JSON string to the specified type.
    /// </summary>
    /// <typeparam name="T">The target type.</typeparam>
    /// <param name="json">The JSON string to deserialize.</param>
    /// <returns>The deserialized object, or null if deserialization fails.</returns>
    public static T? DeserializeObject<T>(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return default;

        try
        {
            return JsonConvert.DeserializeObject<T>(json);
        }
        catch
        {
            return default;
        }
    }

    /// <summary>
    /// Truncates a JSON string to a maximum length for display purposes.
    /// </summary>
    /// <param name="json">The JSON string to truncate.</param>
    /// <param name="maxLength">The maximum length.</param>
    /// <returns>The truncated JSON string with ellipsis if needed.</returns>
    public static string TruncateForDisplay(string json, int maxLength)
    {
        if (string.IsNullOrEmpty(json))
            return string.Empty;

        if (json.Length <= maxLength)
            return json;

        return json.Substring(0, maxLength) + "...";
    }

    /// <summary>
    /// Gets a string value from a JObject by key.
    /// </summary>
    /// <param name="jObject">The JObject to read from.</param>
    /// <param name="key">The key to look up.</param>
    /// <returns>The string value, or empty string if not found.</returns>
    public static string GetStringValue(JObject? jObject, string key)
    {
        if (jObject == null || string.IsNullOrWhiteSpace(key))
            return string.Empty;

        return jObject[key]?.ToString() ?? string.Empty;
    }
}
