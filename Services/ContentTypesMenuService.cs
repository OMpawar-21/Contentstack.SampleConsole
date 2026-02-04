using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Contentstack.Core;
using Contentstack.Core.Internals;
using Contentstack.SampleConsole.Constants;
using Contentstack.SampleConsole.Helpers;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Contentstack.SampleConsole.Services;

/// <summary>
/// Service for handling content types menu operations.
/// </summary>
public class ContentTypesMenuService
{
    private readonly ContentstackService _contentstackService;
    private readonly MenuService _menuService;

    /// <summary>
    /// Initializes a new instance of ContentTypesMenuService.
    /// </summary>
    public ContentTypesMenuService(ContentstackService contentstackService, MenuService menuService)
    {
        _contentstackService = contentstackService;
        _menuService = menuService;
    }

    /// <summary>
    /// Handles the list content types menu option.
    /// </summary>
    public async Task HandleListContentTypesAsync()
    {
        Console.WriteLine("\nContent Types:");
        var contentTypes = await _contentstackService.GetContentTypesAsync();

        if (contentTypes == null || contentTypes.Count == 0)
        {
            Console.WriteLine("  (none returned)\n");
            return;
        }

        // Serialize to show the data shape
        string contentTypesJson = JsonHelper.SerializeObject(contentTypes);
        Console.WriteLine("  [Newtonsoft.Serialize] API response as JSON (first 800 chars):");
        Console.WriteLine("  " + JsonHelper.TruncateForDisplay(contentTypesJson, 800));
        Console.WriteLine();

        // Display each content type
        for (int i = 0; i < contentTypes.Count; i++)
        {
            var ct = contentTypes[i];
            
            // Show deserialization example for first item
            if (i == 0 && ct != null)
            {
                string singleJson = JsonHelper.SerializeObject(ct);
                var parsed = JsonHelper.DeserializeObject<JObject>(singleJson);
                if (parsed != null)
                {
                    var firstUid = JsonHelper.GetStringValue(parsed, "uid");
                    var firstTitle = JsonHelper.GetStringValue(parsed, "title");
                    Console.WriteLine($"  [Newtonsoft.Deserialize] First item JSON -> JObject: uid={firstUid}, title={firstTitle}");
                }
            }

            string uid = ObjectHelper.GetString(ct, "uid");
            string title = ObjectHelper.GetString(ct, "title");
            Console.WriteLine($"  [{i + 1}] uid: {uid}, title: {title}");
        }

        Console.WriteLine();

        // Submenu: fetch schema
        while (true)
        {
            _menuService.ShowContentTypesSubmenu();
            var subChoice = _menuService.ReadInput();

            if (string.IsNullOrEmpty(subChoice) || subChoice == ContentTypesSubmenuOptions.Back)
                return;

            if (subChoice == ContentTypesSubmenuOptions.FetchAllSchemas)
            {
                await HandleFetchAllSchemasAsync();
                continue;
            }

            if (subChoice == ContentTypesSubmenuOptions.FetchSchemaForContentType)
            {
                await HandleFetchSchemaForContentTypeAsync();
                continue;
            }

            Console.WriteLine("  Invalid choice. Enter 1, 2, or 3 (Back).\n");
        }
    }

    /// <summary>
    /// Fetches and displays schema for all content types.
    /// </summary>
    private async Task HandleFetchAllSchemasAsync()
    {
        Console.WriteLine("\n  Fetching schema of all content types...");
        var contentTypesWithSchema = await _contentstackService.GetContentTypesWithSchemaAsync();

        if (contentTypesWithSchema == null || contentTypesWithSchema.Count == 0)
        {
            Console.WriteLine("  (none returned)\n");
            return;
        }

        string schemaJson = JsonHelper.SerializeObject(contentTypesWithSchema);
        Console.WriteLine($"  Schema of all content types (first {AppConstants.MaxSchemaJsonDisplayLength} chars):");
        Console.WriteLine("  " + JsonHelper.TruncateForDisplay(schemaJson, AppConstants.MaxSchemaJsonDisplayLength));

        if (schemaJson.Length > AppConstants.MaxSchemaJsonDisplayLength)
            Console.WriteLine($"  ... (total {schemaJson.Length} chars)");

        Console.WriteLine();
    }

    /// <summary>
    /// Fetches and displays schema for a specific content type.
    /// </summary>
    private async Task HandleFetchSchemaForContentTypeAsync()
    {
        var contentTypeUid = _menuService.PromptInput("  Content type UID: ");

        if (!_menuService.ValidateRequiredInput(contentTypeUid, "Content type UID"))
            return;

        Console.WriteLine($"\n  Fetching schema for content type: {contentTypeUid}");

        try
        {
            var schema = await _contentstackService.GetContentTypeSchemaAsync(contentTypeUid!);
            if (schema != null)
            {
                string schemaJson = JsonHelper.SerializeObject(schema);
                Console.WriteLine("  Schema:");
                Console.WriteLine("  " + schemaJson.Replace("\n", "\n  "));
            }
            else
            {
                Console.WriteLine("  (null)");
            }
        }
        catch (ContentstackException ex)
        {
            Console.WriteLine($"  Error: {ex.Message}");
        }

        Console.WriteLine();
    }
}
