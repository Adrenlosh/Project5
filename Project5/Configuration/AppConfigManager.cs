using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Text.Json;

namespace Project5.Configuration;

public static class AppConfigManager
{

    public static string GetAppDataFolder()
    {
        return Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
    }

    public static string GetConfigurationPath()
    {
        string basePath = OperatingSystem.IsWindows() ||
                         OperatingSystem.IsMacOS() ||
                         OperatingSystem.IsLinux()
            ? GetAppDataFolder()
            : AppContext.BaseDirectory;

        return Path.Combine(basePath, "Project5", "config.json");
    }

    public static IConfiguration BuildConfiguration()
    {
        string configPath = GetConfigurationPath();
        string? configDir = Path.GetDirectoryName(configPath); // 使用可空类型

        if (configDir != null && !Directory.Exists(configDir)) // 检查 configDir 是否为 null
        {
            Directory.CreateDirectory(configDir);
        }

        return new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("defaultconfig.json", true)
            .AddJsonFile(configPath, true, true)
            .Build();
    }

    public static void SaveConfiguration<T>(T configObject)
    {
        string configPath = GetConfigurationPath();
        string? configDir = Path.GetDirectoryName(configPath);

        if (configDir != null && !Directory.Exists(configDir))
        {
            Directory.CreateDirectory(configDir);
        }

        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(configObject, options);
        File.WriteAllText(configPath, json);
    }
}