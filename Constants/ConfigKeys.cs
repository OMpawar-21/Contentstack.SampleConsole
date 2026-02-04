namespace Contentstack.SampleConsole.Constants;

/// <summary>
/// Configuration key constants for App.config and environment variables.
/// </summary>
public static class ConfigKeys
{
    /// <summary>API key configuration key.</summary>
    public const string ApiKey = "api_key";

    /// <summary>Delivery token configuration key.</summary>
    public const string DeliveryToken = "delivery_token";

    /// <summary>Environment configuration key.</summary>
    public const string Environment = "environment";

    /// <summary>Host configuration key.</summary>
    public const string Host = "host";

    /// <summary>API key environment variable name.</summary>
    public const string ApiKeyEnvVar = "CONTENTSTACK_API_KEY";

    /// <summary>Delivery token environment variable name.</summary>
    public const string DeliveryTokenEnvVar = "CONTENTSTACK_DELIVERY_TOKEN";

    /// <summary>Environment environment variable name.</summary>
    public const string EnvironmentEnvVar = "CONTENTSTACK_ENVIRONMENT";

    /// <summary>Host environment variable name.</summary>
    public const string HostEnvVar = "CONTENTSTACK_HOST";
}

/// <summary>
/// Application constants.
/// </summary>
public static class AppConstants
{
    /// <summary>Default locale for queries.</summary>
    public const string DefaultLocale = "en-us";

    /// <summary>Default query limit.</summary>
    public const int DefaultQueryLimit = 10;

    /// <summary>Default taxonomy query limit.</summary>
    public const int DefaultTaxonomyQueryLimit = 20;

    /// <summary>Default timeout in milliseconds.</summary>
    public const int DefaultTimeout = 30000;

    /// <summary>Maximum characters to display for JSON output.</summary>
    public const int MaxJsonDisplayLength = 1000;

    /// <summary>Maximum characters to display for schema JSON output.</summary>
    public const int MaxSchemaJsonDisplayLength = 2000;
}
