using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Contentstack.Core;
using Contentstack.Core.Configuration;
using Contentstack.Core.Models;
using Contentstack.SampleConsole.Constants;
using Contentstack.SampleConsole.Helpers;
using Contentstack.SampleConsole.Models;
using Newtonsoft.Json.Linq;

namespace Contentstack.SampleConsole.Services;

/// <summary>
/// Service wrapper for Contentstack operations, providing a clean interface for content operations.
/// </summary>
public class ContentstackService
{
    private readonly ContentstackClient _client;

    /// <summary>
    /// Initializes a new instance of the ContentstackService.
    /// </summary>
    /// <param name="apiKey">The Contentstack API key.</param>
    /// <param name="deliveryToken">The delivery token.</param>
    /// <param name="environment">The environment name.</param>
    /// <param name="host">Optional API host override.</param>
    public ContentstackService(string apiKey, string deliveryToken, string environment, string? host = null)
    {
        var options = new ContentstackOptions
        {
            ApiKey = apiKey,
            DeliveryToken = deliveryToken,
            Environment = environment,
            Host = host,
            Timeout = AppConstants.DefaultTimeout
        };

        _client = new ContentstackClient(options);
    }

    /// <summary>
    /// Gets the underlying Contentstack client instance.
    /// </summary>
    public ContentstackClient Client => _client;

    /// <summary>
    /// Fetches all content types from the stack.
    /// </summary>
    /// <returns>A list of content types.</returns>
    public async Task<System.Collections.IList?> GetContentTypesAsync()
    {
        return await _client.GetContentTypes();
    }

    /// <summary>
    /// Fetches content types with schema information.
    /// </summary>
    /// <param name="includeGlobalFieldSchema">Whether to include global field schema.</param>
    /// <returns>A list of content types with schema.</returns>
    public async Task<System.Collections.IList?> GetContentTypesWithSchemaAsync(bool includeGlobalFieldSchema = true)
    {
        var param = new Dictionary<string, object>
        {
            { "include_global_field_schema", includeGlobalFieldSchema }
        };

        return await _client.GetContentTypes(param);
    }

    /// <summary>
    /// Fetches the schema for a specific content type.
    /// </summary>
    /// <param name="contentTypeUid">The content type UID.</param>
    /// <param name="includeGlobalFieldSchema">Whether to include global field schema.</param>
    /// <returns>The content type schema as a JObject, or null if not found.</returns>
    public async Task<JObject?> GetContentTypeSchemaAsync(string contentTypeUid, bool includeGlobalFieldSchema = true)
    {
        var param = new Dictionary<string, object>
        {
            { "include_global_field_schema", includeGlobalFieldSchema }
        };

        return await _client.ContentType(contentTypeUid).Fetch(param);
    }

    /// <summary>
    /// Fetches reference field UIDs from a content type schema.
    /// </summary>
    /// <param name="contentTypeUid">The content type UID.</param>
    /// <returns>An array of reference field UIDs.</returns>
    public async Task<string[]> GetReferenceFieldUidsAsync(string contentTypeUid)
    {
        var refUids = new List<string>();

        try
        {
            var schema = await GetContentTypeSchemaAsync(contentTypeUid);
            if (schema == null)
                return refUids.ToArray();

            // Content type schema has "schema" array of field definitions
            var schemaArray = schema["schema"] as JArray;
            if (schemaArray == null)
                return refUids.ToArray();

            foreach (var item in schemaArray)
            {
                if (item is not JObject field)
                    continue;

                var uid = JsonHelper.GetStringValue(field, "uid");
                var dataType = JsonHelper.GetStringValue(field, "data_type");

                if (string.IsNullOrEmpty(uid))
                    continue;

                // Reference and link fields should be included so their entries are expanded
                if (string.Equals(dataType, "reference", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(dataType, "link", StringComparison.OrdinalIgnoreCase))
                {
                    refUids.Add(uid);
                }
            }
        }
        catch
        {
            // If schema fetch fails, return empty; we'll fetch without expanding references
        }

        return refUids.ToArray();
    }

    /// <summary>
    /// Queries entries for a content type with optional filters and reference expansion.
    /// </summary>
    /// <param name="contentTypeUid">The content type UID.</param>
    /// <param name="locale">The locale (defaults to en-us).</param>
    /// <param name="limit">The maximum number of entries to return.</param>
    /// <param name="includeReferences">Whether to automatically include reference fields.</param>
    /// <returns>A collection of entries.</returns>
    public async Task<ContentstackCollection<SampleEntry>?> QueryEntriesAsync(
        string contentTypeUid,
        string locale = AppConstants.DefaultLocale,
        int limit = AppConstants.DefaultQueryLimit,
        bool includeReferences = true)
    {
        var query = _client.ContentType(contentTypeUid)
            .Query()
            .SetLocale(locale)
            .Limit(limit);

        if (includeReferences)
        {
            var refFieldUids = await GetReferenceFieldUidsAsync(contentTypeUid);
            if (refFieldUids.Length > 0)
            {
                query = query.IncludeReference(refFieldUids);
            }
        }

        return await query.Find<SampleEntry>();
    }

    /// <summary>
    /// Fetches a single entry by UID.
    /// </summary>
    /// <param name="contentTypeUid">The content type UID.</param>
    /// <param name="entryUid">The entry UID.</param>
    /// <param name="includeReferences">Whether to automatically include reference fields.</param>
    /// <returns>The entry, or null if not found.</returns>
    public async Task<SampleEntry?> FetchEntryAsync(
        string contentTypeUid,
        string entryUid,
        bool includeReferences = true)
    {
        var entryBuilder = _client.ContentType(contentTypeUid).Entry(entryUid);

        if (includeReferences)
        {
            var refFieldUids = await GetReferenceFieldUidsAsync(contentTypeUid);
            if (refFieldUids.Length > 0)
            {
                entryBuilder = entryBuilder.IncludeReference(refFieldUids);
            }
        }

        return await entryBuilder.Fetch<SampleEntry>();
    }
}
