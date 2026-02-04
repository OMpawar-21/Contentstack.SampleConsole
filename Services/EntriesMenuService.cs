using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Contentstack.Core;
using Contentstack.Core.Models;
using Contentstack.SampleConsole.Constants;
using Contentstack.SampleConsole.Helpers;
using Contentstack.SampleConsole.Models;
using Newtonsoft.Json;

namespace Contentstack.SampleConsole.Services;

/// <summary>
/// Service for handling entries menu operations (query and fetch).
/// </summary>
public class EntriesMenuService
{
    private readonly ContentstackService _contentstackService;
    private readonly MenuService _menuService;

    /// <summary>
    /// Initializes a new instance of EntriesMenuService.
    /// </summary>
    public EntriesMenuService(ContentstackService contentstackService, MenuService menuService)
    {
        _contentstackService = contentstackService;
        _menuService = menuService;
    }

    /// <summary>
    /// Handles the query entries menu option.
    /// </summary>
    public async Task HandleQueryEntriesAsync()
    {
        var contentTypeUid = _menuService.PromptInput(
            "\nContent type UID (or press Enter to try content types until one has entries): ");

        // Optional filter
        var addFilterInput = _menuService.PromptInput("Add filter? (y/n): ");
        bool addFilter = string.Equals(addFilterInput, "y", StringComparison.OrdinalIgnoreCase);

        string? filterFieldUid = null;
        int filterType = 0;
        string? filterValue = null;

        if (addFilter)
        {
            filterFieldUid = _menuService.PromptInput("Field UID (e.g. title, number): ");
            Console.WriteLine("  Query type: 1=Equals, 2=Not equals, 3=Less than, 4=Greater than, 5=Regex, 6=In list");
            var typeStr = _menuService.PromptInput("  Enter (1-6): ");
            int.TryParse(typeStr, out filterType);
            filterValue = _menuService.PromptInput("Value (for In list use comma-separated): ");

            if (string.IsNullOrWhiteSpace(filterFieldUid) || 
                filterType < QueryFilterTypes.MinType || 
                filterType > QueryFilterTypes.MaxType || 
                string.IsNullOrWhiteSpace(filterValue))
            {
                Console.WriteLine("Filter skipped (field UID, type 1-6, and value required).\n");
                addFilter = false;
            }
        }

        // Get all content type UIDs
        var contentTypes = await _contentstackService.GetContentTypesAsync();
        var contentTypeUids = new List<string>();

        if (contentTypes != null)
        {
            foreach (var ct in contentTypes)
            {
                string uid = ObjectHelper.GetString(ct, "uid");
                if (!string.IsNullOrEmpty(uid))
                    contentTypeUids.Add(uid);
            }
        }

        if (contentTypeUids.Count == 0)
        {
            Console.WriteLine("No content types found.\n");
            return;
        }

        // Query entries
        string? usedContentTypeUid = null;
        ContentstackCollection<SampleEntry>? result = null;

        if (!string.IsNullOrEmpty(contentTypeUid))
        {
            result = await QueryEntriesWithFilterAsync(contentTypeUid, addFilter, filterFieldUid, filterType, filterValue);
            usedContentTypeUid = contentTypeUid;
        }
        else
        {
            // Try each content type until one has entries
            foreach (var ctUid in contentTypeUids)
            {
                result = await QueryEntriesWithFilterAsync(ctUid, addFilter, filterFieldUid, filterType, filterValue);
                if (result?.Items != null && result.Items.Any())
                {
                    usedContentTypeUid = ctUid;
                    break;
                }
            }
        }

        PrintQueryResult(result, usedContentTypeUid);
    }

    /// <summary>
    /// Queries entries with optional filter.
    /// </summary>
    private async Task<ContentstackCollection<SampleEntry>?> QueryEntriesWithFilterAsync(
        string contentTypeUid,
        bool addFilter,
        string? filterFieldUid,
        int filterType,
        string? filterValue)
    {
        var query = _contentstackService.Client
            .ContentType(contentTypeUid)
            .Query()
            .SetLocale(AppConstants.DefaultLocale)
            .Limit(AppConstants.DefaultQueryLimit);

        if (addFilter && filterFieldUid != null && filterValue != null)
        {
            query = ApplyQueryFilter(query, filterFieldUid, filterType, filterValue);
        }

        var refFieldUids = await _contentstackService.GetReferenceFieldUidsAsync(contentTypeUid);
        if (refFieldUids.Length > 0)
        {
            query = query.IncludeReference(refFieldUids);
        }

        return await query.Find<SampleEntry>();
    }

    /// <summary>
    /// Applies a single filter condition to the query.
    /// </summary>
    private Query ApplyQueryFilter(Query query, string fieldUid, int queryType, string value)
    {
        return queryType switch
        {
            QueryFilterTypes.EqualsFilter => query.Where(fieldUid, value),
            QueryFilterTypes.NotEquals => query.NotEqualTo(fieldUid, value),
            QueryFilterTypes.LessThan => query.LessThan(fieldUid, value),
            QueryFilterTypes.GreaterThan => query.GreaterThan(fieldUid, value),
            QueryFilterTypes.Regex => query.Regex(fieldUid, value),
            QueryFilterTypes.InList => ApplyInListFilter(query, fieldUid, value),
            _ => query
        };
    }

    /// <summary>
    /// Applies an "In list" filter to the query.
    /// </summary>
    private Query ApplyInListFilter(Query query, string fieldUid, string value)
    {
        var parts = value.Split(',')
            .Select(s => (object)s.Trim())
            .Where(s => ((string)s).Length > 0)
            .ToArray();

        return parts.Length > 0 ? query.ContainedIn(fieldUid, parts) : query;
    }

    /// <summary>
    /// Handles the fetch single entry menu option.
    /// </summary>
    public async Task HandleFetchSingleEntryAsync()
    {
        var contentTypeUid = _menuService.PromptInput("\nContent type UID: ");
        var entryUid = _menuService.PromptInput("Entry UID: ");

        if (!_menuService.ValidateRequiredInput(contentTypeUid, "Content type UID") ||
            !_menuService.ValidateRequiredInput(entryUid, "Entry UID"))
        {
            return;
        }

        var entry = await _contentstackService.FetchEntryAsync(contentTypeUid!, entryUid!);

        Console.WriteLine("\nSingle entry – all fields (including expanded reference entries):");
        if (entry != null)
        {
            string entryJson = JsonHelper.SerializeObject(entry);
            Console.WriteLine("  [Newtonsoft.Serialize] Single entry (C# -> JSON):");
            Console.WriteLine("  " + entryJson);
            var fromJson = JsonHelper.DeserializeObject<SampleEntry>(entryJson);
            Console.WriteLine($"  [Newtonsoft.Deserialize] JSON -> SampleEntry: Uid={fromJson?.Uid}, Title={fromJson?.Title}");
        }
        else
        {
            Console.WriteLine("  (null)");
        }

        Console.WriteLine();
    }

    /// <summary>
    /// Prints query results to the console.
    /// </summary>
    /// <param name="result">The query result collection.</param>
    /// <param name="usedContentTypeUid">The content type UID used for the query.</param>
    public void PrintQueryResult(ContentstackCollection<SampleEntry>? result, string? usedContentTypeUid)
    {
        Console.WriteLine("\nEntries (query) – all fields (including expanded reference entries):");
        
        if (result?.Items == null || !result.Items.Any())
        {
            Console.WriteLine("  (none returned)\n");
            return;
        }

        string entriesJson = JsonHelper.SerializeObject(result.Items);
        Console.WriteLine($"  [Newtonsoft.Serialize] Entries (C# -> JSON), all fields, first {AppConstants.MaxJsonDisplayLength} chars:");
        Console.WriteLine("  " + JsonHelper.TruncateForDisplay(entriesJson, AppConstants.MaxJsonDisplayLength));

        var deserializedEntries = JsonHelper.DeserializeObject<List<SampleEntry>>(entriesJson);
        Console.WriteLine($"  [Newtonsoft.Deserialize] JSON -> List<SampleEntry>, count: {deserializedEntries?.Count ?? 0}");
        Console.WriteLine($"  Content type: {usedContentTypeUid}");
        Console.WriteLine("  Per entry (all fields):");

        foreach (var item in result.Items)
        {
            if (item != null)
            {
                string itemJson = JsonHelper.SerializeObject(item);
                Console.WriteLine("  ---");
                Console.WriteLine("  " + itemJson.Replace("\n", "\n  "));
            }
        }

        Console.WriteLine();
    }
}
