using System;
using System.Collections.Generic;
using System.Configuration;
using Contentstack.SampleConsole.Constants;

namespace Contentstack.SampleConsole.Services;

/// <summary>
/// Service for managing application configuration from App.config and environment variables.
/// </summary>
public class ConfigurationService
{
    /// <summary>
    /// Gets a configuration value from App.config or environment variables.
    /// Priority: App.config first, then environment variable.
    /// </summary>
    /// <param name="appSettingsKey">The key in App.config appSettings section.</param>
    /// <param name="envVarName">The environment variable name.</param>
    /// <returns>The configuration value, or null if not found.</returns>
    public string? GetConfigValue(string appSettingsKey, string envVarName)
    {
        // Try App.config first
        var fromAppConfig = ConfigurationManager.AppSettings[appSettingsKey];
        if (!string.IsNullOrWhiteSpace(fromAppConfig))
            return fromAppConfig;

        // Fall back to environment variable
        return Environment.GetEnvironmentVariable(envVarName);
    }

    /// <summary>
    /// Validates and retrieves all required Contentstack configuration values.
    /// </summary>
    /// <param name="apiKey">Output parameter for the API key.</param>
    /// <param name="deliveryToken">Output parameter for the delivery token.</param>
    /// <param name="environment">Output parameter for the environment.</param>
    /// <param name="host">Output parameter for the host (optional).</param>
    /// <returns>A list of missing configuration keys, empty if all required values are present.</returns>
    public List<string> GetContentstackConfiguration(
        out string? apiKey,
        out string? deliveryToken,
        out string? environment,
        out string? host)
    {
        apiKey = GetConfigValue(ConfigKeys.ApiKey, ConfigKeys.ApiKeyEnvVar);
        deliveryToken = GetConfigValue(ConfigKeys.DeliveryToken, ConfigKeys.DeliveryTokenEnvVar);
        environment = GetConfigValue(ConfigKeys.Environment, ConfigKeys.EnvironmentEnvVar);
        host = GetConfigValue(ConfigKeys.Host, ConfigKeys.HostEnvVar);

        var missing = new List<string>();

        if (string.IsNullOrWhiteSpace(apiKey))
            missing.Add($"{ConfigKeys.ApiKey} (App.config) or {ConfigKeys.ApiKeyEnvVar}");

        if (string.IsNullOrWhiteSpace(deliveryToken))
            missing.Add($"{ConfigKeys.DeliveryToken} (App.config) or {ConfigKeys.DeliveryTokenEnvVar}");

        if (string.IsNullOrWhiteSpace(environment))
            missing.Add($"{ConfigKeys.Environment} (App.config) or {ConfigKeys.EnvironmentEnvVar}");

        return missing;
    }
}
