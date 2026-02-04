using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using Contentstack.Core;
using Contentstack.Core.Configuration;
using Contentstack.Core.Internals;
using Contentstack.Core.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Contentstack.SampleConsole;

static class Program
{
    static async Task Main(string[] args)
    {
        string? apiKey = GetConfigValue("api_key", "CONTENTSTACK_API_KEY");
        string? deliveryToken = GetConfigValue("delivery_token", "CONTENTSTACK_DELIVERY_TOKEN");
        string? environment = GetConfigValue("environment", "CONTENTSTACK_ENVIRONMENT");
        string? host = GetConfigValue("host", "CONTENTSTACK_HOST");

        var missing = new List<string>();
        if (string.IsNullOrWhiteSpace(apiKey)) missing.Add("api_key (App.config) or CONTENTSTACK_API_KEY");
        if (string.IsNullOrWhiteSpace(deliveryToken)) missing.Add("delivery_token (App.config) or CONTENTSTACK_DELIVERY_TOKEN");
        if (string.IsNullOrWhiteSpace(environment)) missing.Add("environment (App.config) or CONTENTSTACK_ENVIRONMENT");

        if (missing.Count > 0)
        {
            Console.WriteLine("Missing required configuration: " + string.Join(", ", missing));
            Console.WriteLine("Set values in App.config or environment variables, then run again.");
            Environment.Exit(1);
        }

        var options = new ContentstackOptions
        {
            ApiKey = apiKey!,
            DeliveryToken = deliveryToken!,
            Environment = environment!,
            Host = host,
            Timeout = 30000
        };
        var stack = new ContentstackClient(options);

        while (true)
        {
            ShowMenu();
            var input = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("Please enter a number (1-7).\n");
                continue;
            }

            try
            {
                switch (input)
                {
                    case "1":
                        await ListContentTypes(stack);
                        break;
                    case "2":
                        await QueryEntries(stack);
                        break;
                    case "3":
                        await FetchSingleEntry(stack);
                        break;
                    case "4":
                        await SyncMenu(stack);
                        break;
                    case "5":
                        await AssetsMenu(stack);
                        break;
                    case "6":
                        await TaxonomyMenu(stack);
                        break;
                    case "7":
                        Console.WriteLine("Goodbye.");
                        return;
                    default:
                        Console.WriteLine("Invalid option. Enter 1-7.\n");
                        break;
                }
            }
            catch (ContentstackException ex)
            {
                Console.WriteLine($"Contentstack error: {ex.Message}\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}\n");
            }
        }
    }

    static void ShowMenu()
    {
        Console.WriteLine("----------------------------------------");
        Console.WriteLine("  Contentstack .NET SDK – Sample Console");
        Console.WriteLine("----------------------------------------");
        Console.WriteLine("  1. List content types");
        Console.WriteLine("  2. Entries (content type wise)");
        Console.WriteLine("  3. Fetch single entry");
        Console.WriteLine("  4. Sync (show total count)");
        Console.WriteLine("  5. Assets");
        Console.WriteLine("  6. Taxonomy Queries");
        Console.WriteLine("  7. Exit");
        Console.WriteLine("----------------------------------------");
        Console.Write("Enter choice (1-7): ");
    }

    static async Task ListContentTypes(ContentstackClient stack)
    {
        Console.WriteLine("\nContent Types:");
        var contentTypes = await stack.GetContentTypes();
        if (contentTypes == null || contentTypes.Count == 0)
        {
            Console.WriteLine("  (none returned)\n");
            return;
        }
        // SERIALIZE: SDK returns IList (API response was deserialized by SDK). Serialize back to JSON to show the data shape.
        string contentTypesJson = JsonConvert.SerializeObject(contentTypes, Formatting.Indented);
        Console.WriteLine("  [Newtonsoft.Serialize] API response as JSON (first 800 chars):");
        Console.WriteLine("  " + (contentTypesJson.Length > 800 ? contentTypesJson.Substring(0, 800) + "..." : contentTypesJson));
        Console.WriteLine();
        for (int i = 0; i < contentTypes.Count; i++)
        {
            var ct = contentTypes[i];
            // DESERIALIZE: JSON string -> JObject. (SDK already deserialized; we show the same step explicitly.)
            if (i == 0 && ct != null)
            {
                string singleJson = JsonConvert.SerializeObject(ct);
                JObject? parsed = JsonConvert.DeserializeObject<JObject>(singleJson);
                if (parsed != null)
                    Console.WriteLine($"  [Newtonsoft.Deserialize] First item JSON -> JObject: uid={parsed["uid"]}, title={parsed["title"]}");
            }
            string uid = GetString(ct, "uid");
            string title = GetString(ct, "title");
            Console.WriteLine($"  [{i + 1}] uid: {uid}, title: {title}");
        }
        Console.WriteLine();

        // Submenu: fetch schema (stay until user chooses Back)
        while (true)
        {
            ShowListContentTypesSubmenu();
            var subChoice = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(subChoice) || subChoice == "3")
                return;
            if (subChoice == "1")
            {
                await FetchSchemaAllContentTypes(stack);
                continue;
            }
            if (subChoice == "2")
            {
                await FetchSchemaForContentType(stack);
                continue;
            }
            Console.WriteLine("  Invalid choice. Enter 1, 2, or 3 (Back).\n");
        }
    }

    static void ShowListContentTypesSubmenu()
    {
        Console.WriteLine("  --- Schema submenu ---");
        Console.WriteLine("    1. Fetch schema of all content types");
        Console.WriteLine("    2. Fetch schema for a particular content type UID");
        Console.WriteLine("    3. Back");
        Console.Write("  Enter choice (1-3): ");
    }

    static async Task FetchSchemaAllContentTypes(ContentstackClient stack)
    {
        Console.WriteLine("\n  Fetching schema of all content types...");
        var param = new Dictionary<string, object> { { "include_global_field_schema", true } };
        var contentTypesWithSchema = await stack.GetContentTypes(param);
        if (contentTypesWithSchema == null || contentTypesWithSchema.Count == 0)
        {
            Console.WriteLine("  (none returned)\n");
            return;
        }
        string schemaJson = JsonConvert.SerializeObject(contentTypesWithSchema, Formatting.Indented);
        Console.WriteLine("  Schema of all content types (first 2000 chars):");
        Console.WriteLine("  " + (schemaJson.Length > 2000 ? schemaJson.Substring(0, 2000) + "..." : schemaJson));
        if (schemaJson.Length > 2000)
            Console.WriteLine("  ... (total " + schemaJson.Length + " chars)");
        Console.WriteLine();
    }

    static async Task FetchSchemaForContentType(ContentstackClient stack)
    {
        Console.Write("  Content type UID: ");
        var contentTypeUid = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(contentTypeUid))
        {
            Console.WriteLine("  Content type UID is required.\n");
            return;
        }
        Console.WriteLine("\n  Fetching schema for content type: " + contentTypeUid);
        var param = new Dictionary<string, object> { { "include_global_field_schema", true } };
        try
        {
            var schema = await stack.ContentType(contentTypeUid).Fetch(param);
            if (schema != null)
            {
                string schemaJson = JsonConvert.SerializeObject(schema, Formatting.Indented);
                Console.WriteLine("  Schema:");
                Console.WriteLine("  " + schemaJson.Replace("\n", "\n  "));
            }
            else
                Console.WriteLine("  (null)");
        }
        catch (ContentstackException ex)
        {
            Console.WriteLine("  Error: " + ex.Message);
        }
        Console.WriteLine();
    }

    static async Task QueryEntries(ContentstackClient stack)
    {
        Console.Write("\nContent type UID (or press Enter to try content types until one has entries): ");
        var contentTypeUid = Console.ReadLine()?.Trim();

        // Optional filter: field + query type + value
        Console.Write("Add filter? (y/n): ");
        var addFilterInput = Console.ReadLine()?.Trim();
        bool addFilter = string.Equals(addFilterInput, "y", StringComparison.OrdinalIgnoreCase);
        string? filterFieldUid = null;
        int filterType = 0;
        string? filterValue = null;
        if (addFilter)
        {
            Console.Write("Field UID (e.g. title, number): ");
            filterFieldUid = Console.ReadLine()?.Trim();
            Console.WriteLine("  Query type: 1=Equals, 2=Not equals, 3=Less than, 4=Greater than, 5=Regex, 6=In list");
            Console.Write("  Enter (1-6): ");
            var typeStr = Console.ReadLine()?.Trim();
            int.TryParse(typeStr, out filterType);
            Console.Write("Value (for In list use comma-separated): ");
            filterValue = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(filterFieldUid) || filterType < 1 || filterType > 6 || string.IsNullOrWhiteSpace(filterValue))
            {
                Console.WriteLine("Filter skipped (field UID, type 1-6, and value required).\n");
                addFilter = false;
            }
        }

        var contentTypes = await stack.GetContentTypes();
        var contentTypeUids = new List<string>();
        if (contentTypes != null)
        {
            for (int i = 0; i < contentTypes.Count; i++)
            {
                string uid = GetString(contentTypes[i], "uid");
                if (!string.IsNullOrEmpty(uid)) contentTypeUids.Add(uid);
            }
        }

        if (contentTypeUids.Count == 0)
        {
            Console.WriteLine("No content types found.\n");
            return;
        }

        string? usedContentTypeUid = null;
        ContentstackCollection<SampleEntry>? result = null;
        if (!string.IsNullOrEmpty(contentTypeUid))
        {
            var refFieldUids = await GetReferenceFieldUidsFromSchema(stack, contentTypeUid);
            var query = stack.ContentType(contentTypeUid).Query().SetLocale("en-us").Limit(10);
            if (addFilter && filterFieldUid != null && filterValue != null)
                query = ApplyQueryFilter(query, filterFieldUid, filterType, filterValue);
            if (refFieldUids.Length > 0)
                query = query.IncludeReference(refFieldUids);
            result = await query.Find<SampleEntry>();
            usedContentTypeUid = contentTypeUid;
        }
        else
        {
            foreach (var ctUid in contentTypeUids)
            {
                var refFieldUids = await GetReferenceFieldUidsFromSchema(stack, ctUid);
                var query = stack.ContentType(ctUid).Query().SetLocale("en-us").Limit(10);
                if (addFilter && filterFieldUid != null && filterValue != null)
                    query = ApplyQueryFilter(query, filterFieldUid, filterType, filterValue);
                if (refFieldUids.Length > 0)
                    query = query.IncludeReference(refFieldUids);
                result = await query.Find<SampleEntry>();
                if (result?.Items != null && result.Items.Any())
                {
                    usedContentTypeUid = ctUid;
                    break;
                }
            }
        }
        PrintQueryResult(result, usedContentTypeUid);
    }

    /// <summary>Applies a single filter condition to the query. Returns the same query instance for chaining.</summary>
    static Query ApplyQueryFilter(Query query, string fieldUid, int queryType, string value)
    {
        switch (queryType)
        {
            case 1:
                return query.Where(fieldUid, value);
            case 2:
                return query.NotEqualTo(fieldUid, value);
            case 3:
                return query.LessThan(fieldUid, value);
            case 4:
                return query.GreaterThan(fieldUid, value);
            case 5:
                return query.Regex(fieldUid, value);
            case 6:
                var parts = value.Split(',').Select(s => (object)s.Trim()).Where(s => ((string)s).Length > 0).ToArray();
                return parts.Length > 0 ? query.ContainedIn(fieldUid, parts) : query;
            default:
                return query;
        }
    }

    static void PrintQueryResult(ContentstackCollection<SampleEntry>? result, string? usedContentTypeUid)
    {
        Console.WriteLine("\nEntries (query) – all fields (including expanded reference entries):");
        if (result?.Items == null || !result.Items.Any())
        {
            Console.WriteLine("  (none returned)\n");
            return;
        }
        string entriesJson = JsonConvert.SerializeObject(result.Items, Formatting.Indented);
        Console.WriteLine("  [Newtonsoft.Serialize] Entries (C# -> JSON), all fields, first 1000 chars:");
        Console.WriteLine("  " + (entriesJson.Length > 1000 ? entriesJson.Substring(0, 1000) + "..." : entriesJson));
        var deserializedEntries = JsonConvert.DeserializeObject<List<SampleEntry>>(entriesJson);
        Console.WriteLine($"  [Newtonsoft.Deserialize] JSON -> List<SampleEntry>, count: {deserializedEntries?.Count ?? 0}");
        Console.WriteLine($"  Content type: {usedContentTypeUid}");
        Console.WriteLine("  Per entry (all fields):");
        foreach (var item in result.Items)
        {
            if (item != null)
            {
                string itemJson = JsonConvert.SerializeObject(item, Formatting.Indented);
                Console.WriteLine("  ---");
                Console.WriteLine("  " + itemJson.Replace("\n", "\n  "));
            }
        }
        Console.WriteLine();
    }

    static async Task FetchSingleEntry(ContentstackClient stack)
    {
        Console.Write("\nContent type UID: ");
        var contentTypeUid = Console.ReadLine()?.Trim();
        Console.Write("Entry UID: ");
        var entryUid = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(contentTypeUid) || string.IsNullOrWhiteSpace(entryUid))
        {
            Console.WriteLine("Both content type UID and entry UID are required.\n");
            return;
        }

        // Include reference fields so referenced entries are returned with full fields (not just uid and _content_type_uid)
        var refFieldUids = await GetReferenceFieldUidsFromSchema(stack, contentTypeUid);
        var entryBuilder = stack.ContentType(contentTypeUid).Entry(entryUid);
        if (refFieldUids.Length > 0)
            entryBuilder = entryBuilder.IncludeReference(refFieldUids);
        var entry = await entryBuilder.Fetch<SampleEntry>();

        Console.WriteLine("\nSingle entry – all fields (including expanded reference entries):");
        if (entry != null)
        {
            string entryJson = JsonConvert.SerializeObject(entry, Formatting.Indented);
            Console.WriteLine("  [Newtonsoft.Serialize] Single entry (C# -> JSON):");
            Console.WriteLine("  " + entryJson);
            SampleEntry? fromJson = JsonConvert.DeserializeObject<SampleEntry>(entryJson);
            Console.WriteLine($"  [Newtonsoft.Deserialize] JSON -> SampleEntry: Uid={fromJson?.Uid}, Title={fromJson?.Title}");
        }
        else
            Console.WriteLine("  (null)");
        Console.WriteLine();
    }

    static async Task SyncMenu(ContentstackClient stack)
    {
        while (true)
        {
            ShowSyncSubmenu();
            var subChoice = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(subChoice) || subChoice == "7")
                return;
            switch (subChoice)
            {
                case "1": await RunFullSync(stack); break;
                case "2": await RunFullSyncWithLocale(stack); break;
                case "3": await RunFullSyncByType(stack); break;
                case "4": await RunFullSyncByContentType(stack); break;
                case "5": await RunDeltaSync(stack); break;
                case "6": await RunSyncPaginationToken(stack); break;
                default: Console.WriteLine("  Invalid choice. Enter 1-6 or 7 (Back).\n"); break;
            }
        }
    }

    static void ShowSyncSubmenu()
    {
        Console.WriteLine("\n  --- Sync API ---");
        Console.WriteLine("    1. Full sync (all content, all pages)");
        Console.WriteLine("    2. Full sync with locale");
        Console.WriteLine("    3. Full sync by type (entries/assets/deleted)");
        Console.WriteLine("    4. Full sync by content type");
        Console.WriteLine("    5. Delta sync (with sync token)");
        Console.WriteLine("    6. Next page (pagination token)");
        Console.WriteLine("    7. Back");
        Console.Write("  Enter choice (1-7): ");
    }

    static void PrintSyncResult(SyncStack? syncResult)
    {
        if (syncResult == null)
        {
            Console.WriteLine("  (null)\n");
            return;
        }
        var summary = new
        {
            syncResult.TotalCount,
            syncResult.SyncToken,
            syncResult.PaginationToken,
            ItemsCount = syncResult.Items?.Count() ?? 0
        };
        string syncJson = JsonConvert.SerializeObject(summary, Formatting.Indented);
        Console.WriteLine("  [Newtonsoft.Serialize] Sync result (C# -> JSON):");
        Console.WriteLine("  " + syncJson.Replace("\n", "\n  "));
        if (!string.IsNullOrEmpty(syncResult.SyncToken))
            Console.WriteLine("  (Save sync_token for delta sync later.)");
        if (!string.IsNullOrEmpty(syncResult.PaginationToken))
            Console.WriteLine("  (Use pagination_token for option 6 to fetch next page.)");
        Console.WriteLine();
    }

    static async Task RunFullSync(ContentstackClient stack)
    {
        Console.WriteLine("\n  Full sync (all pages)...");
        try
        {
            var syncResult = await stack.SyncRecursive();
            PrintSyncResult(syncResult);
        }
        catch (ContentstackException ex) { Console.WriteLine("  Error: " + ex.Message + "\n"); }
    }

    static async Task RunFullSyncWithLocale(ContentstackClient stack)
    {
        Console.Write("  Locale (e.g. en-us): ");
        var locale = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(locale)) { Console.WriteLine("  Locale required.\n"); return; }
        Console.WriteLine("\n  Full sync for locale: " + locale);
        try
        {
            var syncResult = await stack.SyncRecursive(Locale: locale);
            PrintSyncResult(syncResult);
        }
        catch (ContentstackException ex) { Console.WriteLine("  Error: " + ex.Message + "\n"); }
    }

    static async Task RunFullSyncByType(ContentstackClient stack)
    {
        Console.WriteLine("  Sync type: 1=All, 2=EntryPublished, 3=EntryUnpublished, 4=EntryDeleted,");
        Console.WriteLine("             5=AssetPublished, 6=AssetUnpublished, 7=AssetDeleted, 8=ContentTypeDeleted");
        Console.Write("  Enter numbers comma-separated (e.g. 2,5): ");
        var input = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(input)) { Console.WriteLine("  Input required.\n"); return; }

        SyncType syncType = SyncType.Default;
        foreach (var part in input.Split(','))
        {
            switch (part.Trim())
            {
                case "1": syncType = SyncType.All; break;
                case "2": syncType |= SyncType.EntryPublished; break;
                case "3": syncType |= SyncType.EntryUnpublished; break;
                case "4": syncType |= SyncType.EntryDeleted; break;
                case "5": syncType |= SyncType.AssetPublished; break;
                case "6": syncType |= SyncType.AssetUnpublished; break;
                case "7": syncType |= SyncType.AssetDeleted; break;
                case "8": syncType |= SyncType.ContentTypeDeleted; break;
            }
        }
        if (syncType == SyncType.Default)
            syncType = SyncType.All;

        Console.WriteLine("\n  Full sync by type...");
        try
        {
            var syncResult = await stack.SyncRecursive(SyncType: syncType);
            PrintSyncResult(syncResult);
        }
        catch (ContentstackException ex) { Console.WriteLine("  Error: " + ex.Message + "\n"); }
    }

    static async Task RunFullSyncByContentType(ContentstackClient stack)
    {
        Console.Write("  Content type UID: ");
        var contentTypeUid = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(contentTypeUid)) { Console.WriteLine("  Content type UID required.\n"); return; }
        Console.WriteLine("\n  Full sync for content type: " + contentTypeUid);
        try
        {
            var syncResult = await stack.SyncRecursive(ContentTypeUid: contentTypeUid);
            PrintSyncResult(syncResult);
        }
        catch (ContentstackException ex) { Console.WriteLine("  Error: " + ex.Message + "\n"); }
    }

    static async Task RunDeltaSync(ContentstackClient stack)
    {
        Console.Write("  Sync token (from a previous sync): ");
        var syncToken = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(syncToken)) { Console.WriteLine("  Sync token required.\n"); return; }
        Console.WriteLine("\n  Delta sync...");
        try
        {
            var syncResult = await stack.SyncToken(syncToken);
            PrintSyncResult(syncResult);
        }
        catch (ContentstackException ex) { Console.WriteLine("  Error: " + ex.Message + "\n"); }
    }

    static async Task RunSyncPaginationToken(ContentstackClient stack)
    {
        Console.Write("  Pagination token (from a previous sync): ");
        var paginationToken = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(paginationToken)) { Console.WriteLine("  Pagination token required.\n"); return; }
        Console.WriteLine("\n  Fetching next page...");
        try
        {
            var syncResult = await stack.SyncPaginationToken(paginationToken);
            PrintSyncResult(syncResult);
        }
        catch (ContentstackException ex) { Console.WriteLine("  Error: " + ex.Message + "\n"); }
    }

    static async Task TaxonomyMenu(ContentstackClient stack)
    {
        while (true)
        {
            ShowTaxonomySubmenu();
            var subChoice = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(subChoice) || subChoice == "6")
                return;
            if (subChoice == "1" || subChoice == "2" || subChoice == "3" || subChoice == "4" || subChoice == "5")
            {
                await RunTaxonomyQuery(stack, subChoice);
                continue;
            }
            Console.WriteLine("  Invalid choice. Enter 1–5 or 6 (Back).\n");
        }
    }

    static void ShowTaxonomySubmenu()
    {
        Console.WriteLine("\n  --- Taxonomy Queries ---");
        Console.WriteLine("    1. Entries with any term in taxonomy (Exists)");
        Console.WriteLine("    2. Entries: term + parents (EqualAndAbove)");
        Console.WriteLine("    3. Entries: parents only (Above)");
        Console.WriteLine("    4. Entries: term + children (EqualAndBelow)");
        Console.WriteLine("    5. Entries: children only (Below)");
        Console.WriteLine("    6. Back");
        Console.Write("  Enter choice (1-6): ");
    }

    static async Task RunTaxonomyQuery(ContentstackClient stack, string choice)
    {
        Console.Write("  Taxonomy key (e.g. taxonomies.one): ");
        var taxonomyKey = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(taxonomyKey))
        {
            Console.WriteLine("  Taxonomy key is required.\n");
            return;
        }
        string? termUid = null;
        if (choice != "1")
        {
            Console.Write("  Term UID: ");
            termUid = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(termUid))
            {
                Console.WriteLine("  Term UID is required for this option.\n");
                return;
            }
        }
        try
        {
            Query query = stack.Taxonomies().SetLocale("en-us").Limit(20);
            switch (choice)
            {
                case "1":
                    query = query.Exists(taxonomyKey);
                    break;
                case "2":
                    query = ((Taxonomy)query).EqualAndAbove(taxonomyKey, termUid!);
                    break;
                case "3":
                    query = ((Taxonomy)query).Above(taxonomyKey, termUid!);
                    break;
                case "4":
                    query = ((Taxonomy)query).EqualAndBelow(taxonomyKey, termUid!);
                    break;
                case "5":
                    query = ((Taxonomy)query).Below(taxonomyKey, termUid!);
                    break;
            }
            var result = await query.Find<SampleEntry>();
            PrintQueryResult(result, "taxonomy");
        }
        catch (ContentstackException ex)
        {
            Console.WriteLine("  Error: " + ex.Message + "\n");
        }
    }

    static async Task AssetsMenu(ContentstackClient stack)
    {
        while (true)
        {
            ShowAssetsSubmenu();
            var subChoice = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(subChoice) || subChoice == "4")
                return;
            if (subChoice == "1")
            {
                await FetchAllAssets(stack);
                continue;
            }
            if (subChoice == "2")
            {
                await FetchSingleAsset(stack);
                continue;
            }
            if (subChoice == "3")
            {
                await CountAssets(stack);
                continue;
            }
            Console.WriteLine("  Invalid choice. Enter 1, 2, 3, or 4 (Back).\n");
        }
    }

    static void ShowAssetsSubmenu()
    {
        Console.WriteLine("\n  --- Assets / Asset Library ---");
        Console.WriteLine("    1. Fetch all assets (Asset Library)");
        Console.WriteLine("    2. Fetch single asset by UID");
        Console.WriteLine("    3. Count assets");
        Console.WriteLine("    4. Back");
        Console.Write("  Enter choice (1-4): ");
    }

    static async Task FetchAllAssets(ContentstackClient stack)
    {
        Console.WriteLine("\n  Fetching assets (Asset Library)...");
        try
        {
            var collection = await stack.AssetLibrary().SetLocale("en-us").Limit(10).FetchAll();
            if (collection?.Items == null || !collection.Items.Any())
            {
                Console.WriteLine("  (none returned)\n");
                return;
            }
            string assetsJson = JsonConvert.SerializeObject(collection.Items, Formatting.Indented);
            Console.WriteLine("  [Newtonsoft.Serialize] Assets (C# -> JSON), first 1000 chars:");
            Console.WriteLine("  " + (assetsJson.Length > 1000 ? assetsJson.Substring(0, 1000) + "..." : assetsJson));
            Console.WriteLine($"  Total returned: {collection.Items.Count()}");
            Console.WriteLine("  Per asset:");
            foreach (var asset in collection.Items)
            {
                if (asset != null)
                {
                    string itemJson = JsonConvert.SerializeObject(asset, Formatting.Indented);
                    Console.WriteLine("  ---");
                    Console.WriteLine("  " + itemJson.Replace("\n", "\n  "));
                }
            }
            Console.WriteLine();
        }
        catch (ContentstackException ex)
        {
            Console.WriteLine("  Error: " + ex.Message + "\n");
        }
    }

    static async Task FetchSingleAsset(ContentstackClient stack)
    {
        Console.Write("  Asset UID: ");
        var assetUid = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(assetUid))
        {
            Console.WriteLine("  Asset UID is required.\n");
            return;
        }
        Console.WriteLine("\n  Fetching asset: " + assetUid);
        try
        {
            var asset = await stack.Asset(assetUid).Fetch();
            if (asset != null)
            {
                string assetJson = JsonConvert.SerializeObject(asset, Formatting.Indented);
                Console.WriteLine("  [Newtonsoft.Serialize] Single asset (C# -> JSON):");
                Console.WriteLine("  " + assetJson.Replace("\n", "\n  "));
                Console.WriteLine($"  uid: {asset.Uid}, filename: {asset.FileName ?? "(null)"}");
            }
            else
                Console.WriteLine("  (null)");
            Console.WriteLine();
        }
        catch (ContentstackException ex)
        {
            Console.WriteLine("  Error: " + ex.Message + "\n");
        }
    }

    static async Task CountAssets(ContentstackClient stack)
    {
        Console.WriteLine("\n  Counting assets...");
        try
        {
            var result = await stack.AssetLibrary().Count();
            if (result != null)
            {
                string countJson = JsonConvert.SerializeObject(result, Formatting.Indented);
                Console.WriteLine("  [Newtonsoft.Serialize] Count result (C# -> JSON):");
                Console.WriteLine("  " + countJson.Replace("\n", "\n  "));
                var countToken = result["count"];
                if (countToken != null)
                    Console.WriteLine("  Asset count: " + countToken.ToString());
            }
            else
                Console.WriteLine("  (null)");
            Console.WriteLine();
        }
        catch (ContentstackException ex)
        {
            Console.WriteLine("  Error: " + ex.Message + "\n");
        }
    }

    /// <summary>Fetches content type schema and returns UIDs of reference/link fields so we can include them in entry fetch/query.</summary>
    static async Task<string[]> GetReferenceFieldUidsFromSchema(ContentstackClient stack, string contentTypeUid)
    {
        var refUids = new List<string>();
        try
        {
            var param = new Dictionary<string, object> { { "include_global_field_schema", true } };
            var schema = await stack.ContentType(contentTypeUid).Fetch(param);
            if (schema == null) return refUids.ToArray();

            // Content type schema has "schema" array of field definitions; each has "uid" and "data_type"
            var schemaArray = schema["schema"] as JArray;
            if (schemaArray == null) return refUids.ToArray();

            foreach (var item in schemaArray)
            {
                if (item is not JObject field) continue;
                var uid = field["uid"]?.ToString();
                var dataType = field["data_type"]?.ToString();
                if (string.IsNullOrEmpty(uid)) continue;
                // Reference and link fields should be included so their entries are expanded with full fields
                if (string.Equals(dataType, "reference", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(dataType, "link", StringComparison.OrdinalIgnoreCase))
                    refUids.Add(uid);
            }
        }
        catch
        {
            // If schema fetch fails, return empty; we'll fetch without expanding references
        }
        return refUids.ToArray();
    }

    static string? GetConfigValue(string appSettingsKey, string envVarName)
    {
        var fromAppConfig = ConfigurationManager.AppSettings[appSettingsKey];
        if (!string.IsNullOrWhiteSpace(fromAppConfig))
            return fromAppConfig;
        return Environment.GetEnvironmentVariable(envVarName);
    }

    /// <summary>Reads a key from an item that may be Newtonsoft.Json.Linq.JObject (deserialized JSON) or dictionary.</summary>
    static string GetString(object? item, string key)
    {
        if (item == null) return string.Empty;
        if (item is JObject jo && jo[key] != null)
            return jo[key]?.ToString() ?? string.Empty;
        if (item is IDictionary<string, object> dict && dict.TryGetValue(key, out var v) && v != null)
            return v.ToString() ?? string.Empty;
        return string.Empty;
    }
}
