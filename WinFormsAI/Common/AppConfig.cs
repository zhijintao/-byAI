using Microsoft.Extensions.Configuration;

namespace WinFormsAI.Common;

/// <summary>
/// 应用配置读取器：基于 appsettings.json
/// </summary>
public static class AppConfig
{
    private static IConfigurationRoot _config;

    /// <summary>初始化加载 appsettings.json</summary>
    public static void Load(string basePath = null)
    {
        basePath ??= AppDomain.CurrentDomain.BaseDirectory;
        _config = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();
    }

    public static IConfigurationRoot Root => _config;

    /// <summary>数据库连接串</summary>
    public static string DbConnectionString => _config["Database:ConnectionString"];

    /// <summary>是否自动建表</summary>
    public static bool AutoCreateTable =>
        bool.TryParse(_config["Database:AutoCreateTable"], out var v) && v;

    /// <summary>是否开启 SQL 日志</summary>
    public static bool EnableSqlLog =>
        bool.TryParse(_config["Database:EnableSqlLog"], out var v) && v;

    /// <summary>PLC IP</summary>
    public static string PlcIp => _config["Plc:IpAddress"];

    public static int PlcPort => int.TryParse(_config["Plc:Port"], out var p) ? p : 102;

    public static int PlcRack => int.TryParse(_config["Plc:Rack"], out var r) ? r : 0;

    public static int PlcSlot => int.TryParse(_config["Plc:Slot"], out var s) ? s : 1;

    public static int PlcTimeout => int.TryParse(_config["Plc:Timeout"], out var t) ? t : 3000;

    public static bool PlcAutoReconnect =>
        !bool.TryParse(_config["Plc:AutoReconnect"], out var v) || v;

    public static int PlcHeartbeatMs => int.TryParse(_config["Plc:HeartbeatIntervalMs"], out var h) ? h : 5000;

    public static int PlcRetryCount => int.TryParse(_config["Plc:RetryCount"], out var r) ? r : 3;

    public static string PlcHeartbeatAddress => _config["Plc:HeartbeatAddress"] ?? "M0.0";

    public static string EncryptKey => _config["Security:EncryptKey"] ?? "WinFormsAI@2024#SecureKey!";

    public static int DashboardRefreshMs =>
        int.TryParse(_config["Dashboard:RefreshIntervalMs"], out var d) ? d : 2000;

    public static int ProductionTarget =>
        int.TryParse(_config["Dashboard:ProductionTarget"], out var p) ? p : 10000;

    /// <summary>保存修改后的连接串/PLC 参数到 appsettings.json</summary>
    public static void Save(Dictionary<string, string> updates)
    {
        var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
        var json = File.ReadAllText(path);
        var root = System.Text.Json.Nodes.JsonNode.Parse(json) as System.Text.Json.Nodes.JsonObject;
        foreach (var kv in updates)
        {
            var keys = kv.Key.Split(':');
            var node = root;
            for (int i = 0; i < keys.Length - 1; i++)
            {
                node = node[keys[i]] as System.Text.Json.Nodes.JsonObject;
            }
            node[keys[^1]] = kv.Value;
        }
        File.WriteAllText(path, root.ToJsonString(new System.Text.Json.JsonSerializerOptions { WriteIndented = true }));
        // 重新加载
        Load();
    }
}
