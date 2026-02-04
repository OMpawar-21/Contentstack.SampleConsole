using System;
using System.Linq;
using System.Threading.Tasks;
using Contentstack.Core;
using Contentstack.Core.Internals;
using Contentstack.Core.Models;
using Contentstack.SampleConsole.Constants;
using Contentstack.SampleConsole.Helpers;
using Newtonsoft.Json;

namespace Contentstack.SampleConsole.Services;

/// <summary>
/// Service for handling sync menu operations.
/// </summary>
public class SyncMenuService
{
    private readonly ContentstackClient _client;
    private readonly MenuService _menuService;

    /// <summary>
    /// Initializes a new instance of SyncMenuService.
    /// </summary>
    public SyncMenuService(ContentstackClient client, MenuService menuService)
    {
        _client = client;
        _menuService = menuService;
    }

    /// <summary>
    /// Handles the sync menu with submenu options.
    /// </summary>
    public async Task HandleSyncMenuAsync()
    {
        while (true)
        {
            _menuService.ShowSyncSubmenu();
            var subChoice = _menuService.ReadInput();

            if (string.IsNullOrEmpty(subChoice) || subChoice == SyncSubmenuOptions.Back)
                return;

            switch (subChoice)
            {
                case SyncSubmenuOptions.FullSync:
                    await RunFullSyncAsync();
                    break;
                case SyncSubmenuOptions.FullSyncWithLocale:
                    await RunFullSyncWithLocaleAsync();
                    break;
                case SyncSubmenuOptions.FullSyncByType:
                    await RunFullSyncByTypeAsync();
                    break;
                case SyncSubmenuOptions.FullSyncByContentType:
                    await RunFullSyncByContentTypeAsync();
                    break;
                case SyncSubmenuOptions.DeltaSync:
                    await RunDeltaSyncAsync();
                    break;
                case SyncSubmenuOptions.SyncPaginationToken:
                    await RunSyncPaginationTokenAsync();
                    break;
                default:
                    Console.WriteLine("  Invalid choice. Enter 1-6 or 7 (Back).\n");
                    break;
            }
        }
    }

    /// <summary>
    /// Runs a full sync (all content, all pages).
    /// </summary>
    private async Task RunFullSyncAsync()
    {
        Console.WriteLine("\n  Full sync (all pages)...");
        try
        {
            var syncResult = await _client.SyncRecursive();
            PrintSyncResult(syncResult);
        }
        catch (ContentstackException ex)
        {
            Console.WriteLine($"  Error: {ex.Message}\n");
        }
    }

    /// <summary>
    /// Runs a full sync with a specific locale.
    /// </summary>
    private async Task RunFullSyncWithLocaleAsync()
    {
        var locale = _menuService.PromptInput("  Locale (e.g. en-us): ");
        if (!_menuService.ValidateRequiredInput(locale, "Locale"))
            return;

        Console.WriteLine($"\n  Full sync for locale: {locale}");
        try
        {
            var syncResult = await _client.SyncRecursive(Locale: locale);
            PrintSyncResult(syncResult);
        }
        catch (ContentstackException ex)
        {
            Console.WriteLine($"  Error: {ex.Message}\n");
        }
    }

    /// <summary>
    /// Runs a full sync filtered by sync type.
    /// </summary>
    private async Task RunFullSyncByTypeAsync()
    {
        Console.WriteLine("  Sync type: 1=All, 2=EntryPublished, 3=EntryUnpublished, 4=EntryDeleted,");
        Console.WriteLine("             5=AssetPublished, 6=AssetUnpublished, 7=AssetDeleted, 8=ContentTypeDeleted");
        var input = _menuService.PromptInput("  Enter numbers comma-separated (e.g. 2,5): ");

        if (!_menuService.ValidateRequiredInput(input, "Input"))
            return;

        SyncType syncType = SyncType.Default;
        foreach (var part in input!.Split(','))
        {
            switch (part.Trim())
            {
                case SyncTypeOptions.All:
                    syncType = SyncType.All;
                    break;
                case SyncTypeOptions.EntryPublished:
                    syncType |= SyncType.EntryPublished;
                    break;
                case SyncTypeOptions.EntryUnpublished:
                    syncType |= SyncType.EntryUnpublished;
                    break;
                case SyncTypeOptions.EntryDeleted:
                    syncType |= SyncType.EntryDeleted;
                    break;
                case SyncTypeOptions.AssetPublished:
                    syncType |= SyncType.AssetPublished;
                    break;
                case SyncTypeOptions.AssetUnpublished:
                    syncType |= SyncType.AssetUnpublished;
                    break;
                case SyncTypeOptions.AssetDeleted:
                    syncType |= SyncType.AssetDeleted;
                    break;
                case SyncTypeOptions.ContentTypeDeleted:
                    syncType |= SyncType.ContentTypeDeleted;
                    break;
            }
        }

        if (syncType == SyncType.Default)
            syncType = SyncType.All;

        Console.WriteLine("\n  Full sync by type...");
        try
        {
            var syncResult = await _client.SyncRecursive(SyncType: syncType);
            PrintSyncResult(syncResult);
        }
        catch (ContentstackException ex)
        {
            Console.WriteLine($"  Error: {ex.Message}\n");
        }
    }

    /// <summary>
    /// Runs a full sync filtered by content type.
    /// </summary>
    private async Task RunFullSyncByContentTypeAsync()
    {
        var contentTypeUid = _menuService.PromptInput("  Content type UID: ");
        if (!_menuService.ValidateRequiredInput(contentTypeUid, "Content type UID"))
            return;

        Console.WriteLine($"\n  Full sync for content type: {contentTypeUid}");
        try
        {
            var syncResult = await _client.SyncRecursive(ContentTypeUid: contentTypeUid);
            PrintSyncResult(syncResult);
        }
        catch (ContentstackException ex)
        {
            Console.WriteLine($"  Error: {ex.Message}\n");
        }
    }

    /// <summary>
    /// Runs a delta sync using a sync token.
    /// </summary>
    private async Task RunDeltaSyncAsync()
    {
        var syncToken = _menuService.PromptInput("  Sync token (from a previous sync): ");
        if (!_menuService.ValidateRequiredInput(syncToken, "Sync token"))
            return;

        Console.WriteLine("\n  Delta sync...");
        try
        {
            var syncResult = await _client.SyncToken(syncToken);
            PrintSyncResult(syncResult);
        }
        catch (ContentstackException ex)
        {
            Console.WriteLine($"  Error: {ex.Message}\n");
        }
    }

    /// <summary>
    /// Fetches the next page using a pagination token.
    /// </summary>
    private async Task RunSyncPaginationTokenAsync()
    {
        var paginationToken = _menuService.PromptInput("  Pagination token (from a previous sync): ");
        if (!_menuService.ValidateRequiredInput(paginationToken, "Pagination token"))
            return;

        Console.WriteLine("\n  Fetching next page...");
        try
        {
            var syncResult = await _client.SyncPaginationToken(paginationToken);
            PrintSyncResult(syncResult);
        }
        catch (ContentstackException ex)
        {
            Console.WriteLine($"  Error: {ex.Message}\n");
        }
    }

    /// <summary>
    /// Prints sync result summary to the console.
    /// </summary>
    private void PrintSyncResult(SyncStack? syncResult)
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

        string syncJson = JsonHelper.SerializeObject(summary);
        Console.WriteLine("  [Newtonsoft.Serialize] Sync result (C# -> JSON):");
        Console.WriteLine("  " + syncJson.Replace("\n", "\n  "));

        if (!string.IsNullOrEmpty(syncResult.SyncToken))
            Console.WriteLine("  (Save sync_token for delta sync later.)");

        if (!string.IsNullOrEmpty(syncResult.PaginationToken))
            Console.WriteLine("  (Use pagination_token for option 6 to fetch next page.)");

        Console.WriteLine();
    }
}
