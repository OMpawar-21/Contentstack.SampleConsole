using System.Linq;
using System.Threading.Tasks;
using Contentstack.Core;
using Contentstack.Core.Internals;
using Contentstack.SampleConsole.Constants;
using Contentstack.SampleConsole.Helpers;
using Newtonsoft.Json.Linq;

namespace Contentstack.SampleConsole.Services;

/// <summary>
/// Service for handling assets menu operations.
/// </summary>
public class AssetsMenuService
{
    private readonly ContentstackClient _client;
    private readonly MenuService _menuService;

    /// <summary>
    /// Initializes a new instance of AssetsMenuService.
    /// </summary>
    public AssetsMenuService(ContentstackClient client, MenuService menuService)
    {
        _client = client;
        _menuService = menuService;
    }

    /// <summary>
    /// Handles the assets menu with submenu options.
    /// </summary>
    public async Task HandleAssetsMenuAsync()
    {
        while (true)
        {
            _menuService.ShowAssetsSubmenu();
            var subChoice = _menuService.ReadInput();

            if (string.IsNullOrEmpty(subChoice) || subChoice == AssetsSubmenuOptions.Back)
                return;

            switch (subChoice)
            {
                case AssetsSubmenuOptions.FetchAllAssets:
                    await FetchAllAssetsAsync();
                    break;
                case AssetsSubmenuOptions.FetchSingleAsset:
                    await FetchSingleAssetAsync();
                    break;
                case AssetsSubmenuOptions.CountAssets:
                    await CountAssetsAsync();
                    break;
                default:
                    Console.WriteLine("  Invalid choice. Enter 1, 2, 3, or 4 (Back).\n");
                    break;
            }
        }
    }

    /// <summary>
    /// Fetches and displays all assets from the asset library.
    /// </summary>
    private async Task FetchAllAssetsAsync()
    {
        Console.WriteLine("\n  Fetching assets (Asset Library)...");
        try
        {
            var collection = await _client.AssetLibrary()
                .SetLocale(AppConstants.DefaultLocale)
                .Limit(AppConstants.DefaultQueryLimit)
                .FetchAll();

            if (collection?.Items == null || !collection.Items.Any())
            {
                Console.WriteLine("  (none returned)\n");
                return;
            }

            string assetsJson = JsonHelper.SerializeObject(collection.Items);
            Console.WriteLine($"  [Newtonsoft.Serialize] Assets (C# -> JSON), first {AppConstants.MaxJsonDisplayLength} chars:");
            Console.WriteLine("  " + JsonHelper.TruncateForDisplay(assetsJson, AppConstants.MaxJsonDisplayLength));
            Console.WriteLine($"  Total returned: {collection.Items.Count()}");
            Console.WriteLine("  Per asset:");

            foreach (var asset in collection.Items)
            {
                if (asset != null)
                {
                    string itemJson = JsonHelper.SerializeObject(asset);
                    Console.WriteLine("  ---");
                    Console.WriteLine("  " + itemJson.Replace("\n", "\n  "));
                }
            }

            Console.WriteLine();
        }
        catch (ContentstackException ex)
        {
            Console.WriteLine($"  Error: {ex.Message}\n");
        }
    }

    /// <summary>
    /// Fetches and displays a single asset by UID.
    /// </summary>
    private async Task FetchSingleAssetAsync()
    {
        var assetUid = _menuService.PromptInput("  Asset UID: ");
        if (!_menuService.ValidateRequiredInput(assetUid, "Asset UID"))
            return;

        Console.WriteLine($"\n  Fetching asset: {assetUid}");
        try
        {
            var asset = await _client.Asset(assetUid).Fetch();
            if (asset != null)
            {
                string assetJson = JsonHelper.SerializeObject(asset);
                Console.WriteLine("  [Newtonsoft.Serialize] Single asset (C# -> JSON):");
                Console.WriteLine("  " + assetJson.Replace("\n", "\n  "));
                Console.WriteLine($"  uid: {asset.Uid}, filename: {asset.FileName ?? "(null)"}");
            }
            else
            {
                Console.WriteLine("  (null)");
            }

            Console.WriteLine();
        }
        catch (ContentstackException ex)
        {
            Console.WriteLine($"  Error: {ex.Message}\n");
        }
    }

    /// <summary>
    /// Counts and displays the total number of assets.
    /// </summary>
    private async Task CountAssetsAsync()
    {
        Console.WriteLine("\n  Counting assets...");
        try
        {
            var result = await _client.AssetLibrary().Count();
            if (result != null)
            {
                string countJson = JsonHelper.SerializeObject(result);
                Console.WriteLine("  [Newtonsoft.Serialize] Count result (C# -> JSON):");
                Console.WriteLine("  " + countJson.Replace("\n", "\n  "));
                var countToken = result["count"];
                if (countToken != null)
                    Console.WriteLine($"  Asset count: {countToken}");
            }
            else
            {
                Console.WriteLine("  (null)");
            }

            Console.WriteLine();
        }
        catch (ContentstackException ex)
        {
            Console.WriteLine($"  Error: {ex.Message}\n");
        }
    }
}
