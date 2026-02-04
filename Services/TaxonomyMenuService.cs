using System.Threading.Tasks;
using Contentstack.Core;
using Contentstack.Core.Internals;
using Contentstack.Core.Models;
using Contentstack.SampleConsole.Constants;
using Contentstack.SampleConsole.Models;

namespace Contentstack.SampleConsole.Services;

/// <summary>
/// Service for handling taxonomy menu operations.
/// </summary>
public class TaxonomyMenuService
{
    private readonly ContentstackClient _client;
    private readonly MenuService _menuService;
    private readonly EntriesMenuService _entriesMenuService;

    /// <summary>
    /// Initializes a new instance of TaxonomyMenuService.
    /// </summary>
    public TaxonomyMenuService(ContentstackClient client, MenuService menuService, EntriesMenuService entriesMenuService)
    {
        _client = client;
        _menuService = menuService;
        _entriesMenuService = entriesMenuService;
    }

    /// <summary>
    /// Handles the taxonomy menu with submenu options.
    /// </summary>
    public async Task HandleTaxonomyMenuAsync()
    {
        while (true)
        {
            _menuService.ShowTaxonomySubmenu();
            var subChoice = _menuService.ReadInput();

            if (string.IsNullOrEmpty(subChoice) || subChoice == TaxonomySubmenuOptions.Back)
                return;

            if (subChoice == TaxonomySubmenuOptions.Exists ||
                subChoice == TaxonomySubmenuOptions.EqualAndAbove ||
                subChoice == TaxonomySubmenuOptions.Above ||
                subChoice == TaxonomySubmenuOptions.EqualAndBelow ||
                subChoice == TaxonomySubmenuOptions.Below)
            {
                await RunTaxonomyQueryAsync(subChoice);
                continue;
            }

            Console.WriteLine("  Invalid choice. Enter 1–5 or 6 (Back).\n");
        }
    }

    /// <summary>
    /// Runs a taxonomy query based on the selected option.
    /// </summary>
    private async Task RunTaxonomyQueryAsync(string choice)
    {
        var taxonomyKey = _menuService.PromptInput("  Taxonomy key (e.g. taxonomies.one): ");
        if (!_menuService.ValidateRequiredInput(taxonomyKey, "Taxonomy key"))
            return;

        string? termUid = null;
        if (choice != TaxonomySubmenuOptions.Exists)
        {
            termUid = _menuService.PromptInput("  Term UID: ");
            if (!_menuService.ValidateRequiredInput(termUid, "Term UID"))
                return;
        }

        try
        {
            Query query = _client.Taxonomies()
                .SetLocale(AppConstants.DefaultLocale)
                .Limit(AppConstants.DefaultTaxonomyQueryLimit);

            query = choice switch
            {
                TaxonomySubmenuOptions.Exists => query.Exists(taxonomyKey!),
                TaxonomySubmenuOptions.EqualAndAbove => ((Taxonomy)query).EqualAndAbove(taxonomyKey!, termUid!),
                TaxonomySubmenuOptions.Above => ((Taxonomy)query).Above(taxonomyKey!, termUid!),
                TaxonomySubmenuOptions.EqualAndBelow => ((Taxonomy)query).EqualAndBelow(taxonomyKey!, termUid!),
                TaxonomySubmenuOptions.Below => ((Taxonomy)query).Below(taxonomyKey!, termUid!),
                _ => query
            };

            var result = await query.Find<SampleEntry>();
            
            // Use the entries menu service to print results
            _entriesMenuService.PrintQueryResult(result, "taxonomy");
        }
        catch (ContentstackException ex)
        {
            Console.WriteLine($"  Error: {ex.Message}\n");
        }
    }
}
