using System;
using System.Threading.Tasks;
using Contentstack.Core;
using Contentstack.Core.Models;
using Contentstack.SampleConsole.Constants;
using Contentstack.SampleConsole.Helpers;
using Contentstack.SampleConsole.Models;
using Newtonsoft.Json;

namespace Contentstack.SampleConsole.Services;

/// <summary>
/// Service for displaying menus and handling user input in the console application.
/// </summary>
public class MenuService
{
    /// <summary>
    /// Displays the main menu options.
    /// </summary>
    public void ShowMainMenu()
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

    /// <summary>
    /// Displays the content types submenu.
    /// </summary>
    public void ShowContentTypesSubmenu()
    {
        Console.WriteLine("  --- Schema submenu ---");
        Console.WriteLine("    1. Fetch schema of all content types");
        Console.WriteLine("    2. Fetch schema for a particular content type UID");
        Console.WriteLine("    3. Back");
        Console.Write("  Enter choice (1-3): ");
    }

    /// <summary>
    /// Displays the sync submenu.
    /// </summary>
    public void ShowSyncSubmenu()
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

    /// <summary>
    /// Displays the assets submenu.
    /// </summary>
    public void ShowAssetsSubmenu()
    {
        Console.WriteLine("\n  --- Assets / Asset Library ---");
        Console.WriteLine("    1. Fetch all assets (Asset Library)");
        Console.WriteLine("    2. Fetch single asset by UID");
        Console.WriteLine("    3. Count assets");
        Console.WriteLine("    4. Back");
        Console.Write("  Enter choice (1-4): ");
    }

    /// <summary>
    /// Displays the taxonomy submenu.
    /// </summary>
    public void ShowTaxonomySubmenu()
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

    /// <summary>
    /// Reads a line from the console and trims whitespace.
    /// </summary>
    /// <returns>The trimmed input, or null if empty.</returns>
    public string? ReadInput()
    {
        return Console.ReadLine()?.Trim();
    }

    /// <summary>
    /// Prompts the user for input with a message.
    /// </summary>
    /// <param name="prompt">The prompt message.</param>
    /// <returns>The trimmed input, or null if empty.</returns>
    public string? PromptInput(string prompt)
    {
        Console.Write(prompt);
        return ReadInput();
    }

    /// <summary>
    /// Validates that a required input is not empty.
    /// </summary>
    /// <param name="input">The input to validate.</param>
    /// <param name="fieldName">The name of the field for error messages.</param>
    /// <returns>True if valid, false otherwise.</returns>
    public bool ValidateRequiredInput(string? input, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine($"{fieldName} is required.\n");
            return false;
        }

        return true;
    }
}
