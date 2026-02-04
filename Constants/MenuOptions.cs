namespace Contentstack.SampleConsole.Constants;

/// <summary>
/// Constants for main menu options and submenu options.
/// </summary>
public static class MenuOptions
{
    /// <summary>List content types option.</summary>
    public const string ListContentTypes = "1";

    /// <summary>Query entries option.</summary>
    public const string QueryEntries = "2";

    /// <summary>Fetch single entry option.</summary>
    public const string FetchSingleEntry = "3";

    /// <summary>Sync menu option.</summary>
    public const string SyncMenu = "4";

    /// <summary>Assets menu option.</summary>
    public const string AssetsMenu = "5";

    /// <summary>Taxonomy menu option.</summary>
    public const string TaxonomyMenu = "6";

    /// <summary>Exit application option.</summary>
    public const string Exit = "7";

    /// <summary>Back option for submenus.</summary>
    public const string Back = "7";

    /// <summary>Minimum valid menu option.</summary>
    public const int MinOption = 1;

    /// <summary>Maximum valid menu option.</summary>
    public const int MaxOption = 7;
}

/// <summary>
/// Constants for content types submenu options.
/// </summary>
public static class ContentTypesSubmenuOptions
{
    /// <summary>Fetch schema of all content types.</summary>
    public const string FetchAllSchemas = "1";

    /// <summary>Fetch schema for a particular content type.</summary>
    public const string FetchSchemaForContentType = "2";

    /// <summary>Back to main menu.</summary>
    public const string Back = "3";
}

/// <summary>
/// Constants for sync submenu options.
/// </summary>
public static class SyncSubmenuOptions
{
    /// <summary>Full sync (all content, all pages).</summary>
    public const string FullSync = "1";

    /// <summary>Full sync with locale.</summary>
    public const string FullSyncWithLocale = "2";

    /// <summary>Full sync by type (entries/assets/deleted).</summary>
    public const string FullSyncByType = "3";

    /// <summary>Full sync by content type.</summary>
    public const string FullSyncByContentType = "4";

    /// <summary>Delta sync (with sync token).</summary>
    public const string DeltaSync = "5";

    /// <summary>Next page (pagination token).</summary>
    public const string SyncPaginationToken = "6";

    /// <summary>Back to main menu.</summary>
    public const string Back = "7";
}

/// <summary>
/// Constants for assets submenu options.
/// </summary>
public static class AssetsSubmenuOptions
{
    /// <summary>Fetch all assets (Asset Library).</summary>
    public const string FetchAllAssets = "1";

    /// <summary>Fetch single asset by UID.</summary>
    public const string FetchSingleAsset = "2";

    /// <summary>Count assets.</summary>
    public const string CountAssets = "3";

    /// <summary>Back to main menu.</summary>
    public const string Back = "4";
}

/// <summary>
/// Constants for taxonomy submenu options.
/// </summary>
public static class TaxonomySubmenuOptions
{
    /// <summary>Entries with any term in taxonomy (Exists).</summary>
    public const string Exists = "1";

    /// <summary>Entries: term + parents (EqualAndAbove).</summary>
    public const string EqualAndAbove = "2";

    /// <summary>Entries: parents only (Above).</summary>
    public const string Above = "3";

    /// <summary>Entries: term + children (EqualAndBelow).</summary>
    public const string EqualAndBelow = "4";

    /// <summary>Entries: children only (Below).</summary>
    public const string Below = "5";

    /// <summary>Back to main menu.</summary>
    public const string Back = "6";
}

/// <summary>
/// Constants for query filter types.
/// </summary>
public static class QueryFilterTypes
{
    /// <summary>Equals filter.</summary>
    public const int EqualsFilter = 1;

    /// <summary>Not equals filter.</summary>
    public const int NotEquals = 2;

    /// <summary>Less than filter.</summary>
    public const int LessThan = 3;

    /// <summary>Greater than filter.</summary>
    public const int GreaterThan = 4;

    /// <summary>Regex filter.</summary>
    public const int Regex = 5;

    /// <summary>In list filter.</summary>
    public const int InList = 6;

    /// <summary>Minimum valid filter type.</summary>
    public const int MinType = 1;

    /// <summary>Maximum valid filter type.</summary>
    public const int MaxType = 6;
}

/// <summary>
/// Constants for sync type options.
/// </summary>
public static class SyncTypeOptions
{
    /// <summary>All sync types.</summary>
    public const string All = "1";

    /// <summary>Entry published.</summary>
    public const string EntryPublished = "2";

    /// <summary>Entry unpublished.</summary>
    public const string EntryUnpublished = "3";

    /// <summary>Entry deleted.</summary>
    public const string EntryDeleted = "4";

    /// <summary>Asset published.</summary>
    public const string AssetPublished = "5";

    /// <summary>Asset unpublished.</summary>
    public const string AssetUnpublished = "6";

    /// <summary>Asset deleted.</summary>
    public const string AssetDeleted = "7";

    /// <summary>Content type deleted.</summary>
    public const string ContentTypeDeleted = "8";
}
