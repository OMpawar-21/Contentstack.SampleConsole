using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Contentstack.SampleConsole.Models;

/// <summary>
/// Entry model that preserves all independent fields from the API.
/// uid and title are strongly typed; all other fields are stored in AdditionalData.
/// </summary>
public class SampleEntry
{
    [JsonProperty("uid")]
    public string Uid { get; set; } = string.Empty;

    [JsonProperty("title")]
    public string? Title { get; set; }

    /// <summary>All other fields from the API (independent fields beyond uid/title).</summary>
    [JsonExtensionData]
    public IDictionary<string, JToken>? AdditionalData { get; set; }
}
