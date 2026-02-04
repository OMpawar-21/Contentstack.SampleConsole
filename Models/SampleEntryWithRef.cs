using System.Collections.Generic;
using Contentstack.Core.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Contentstack.SampleConsole.Models;

/// <summary>
/// Entry model with reference field(s) expanded and all independent fields preserved.
/// Use with Query.IncludeReference("field_uid"). All other API fields are in AdditionalData.
/// </summary>
public class SampleEntryWithRef
{
    [JsonProperty("uid")]
    public string Uid { get; set; } = string.Empty;

    [JsonProperty("title")]
    public string? Title { get; set; }

    [JsonProperty("reference")]
    public List<Entry>? Reference { get; set; }

    /// <summary>All other independent fields from the API (beyond uid, title, reference).</summary>
    [JsonExtensionData]
    public IDictionary<string, JToken>? AdditionalData { get; set; }
}
