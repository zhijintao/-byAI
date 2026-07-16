using SqlSugar;
using WinFormsAI.Entities;

namespace WinFormsAI.DbContext;

/// <summary>
/// SqlSugar 数据库上下文（单例）
/// 管理连接与连接池，提供全局访问入口
/// </summary>
public sealed class SqlSugarContext : IDisposable
{
    private static readonly Lazy<SqlSugarContext> _instance =
        new Lazy<SqlSugarContext>(() => new SqlSugarContext());

    /// <summary>全局单例</summary>
    public static SqlSugarContext Instance => _instance.Value;

    /// <summary>SqlSugar 客户端</summary>
    public SqlSugarClient Db { get; private set; }

    /// <summary>当前数据库连接串（提供给 NLog Database target 使用）</summary>
    public static string ConnectionString { get; private set; }

    private SqlSugarContext() { }

    /// <summary>
    /// 初始化数据库连接
    /// </summary>
    /// <param name="connectionString">MySQL 连接串</param>
    /// <param name="enableSqlLog">是否输出 SQL 日志</param>
    public void Init(string connectionString, bool enableSqlLog = false)
    {
        ConnectionString = connectionString;

        Db = new SqlSugarClient(new ConnectionConfig
        {
            ConnectionString = connectionString,
            DbType = DbType.MySql,
            IsAutoCloseConnection = true,
            InitKeyType = InitKeyType.Attribute,
            ConfigureExternalServices = new ConfigureExternalServices
            {
                EntityService = (property, column) =>
                {
                    // 统一设置 nullable 处理
                    if (column.IsPrimarykey == false && property.PropertyType.IsGenericType &&
                        property.PropertyType.GetGenericTypeDefinition() == typeof(Nullable<>))
                    {
                        column.IsNullable = true;
                    }
                }
            }
        });

        if (enableSqlLog)
        {
            Db.Aop.OnLogExecuting = (sql, pars) =>
            {
                System.Diagnostics.Debug.WriteLine($"[SqlSugar] {sql}");
            };
        }
    }

    public void Dispose()
    {
        Db?.Dispose();
    }

    /// <summary>
    /// 重新加载连接串并重建客户端（用于运行时修改数据库连接）
    /// </summary>
    public void Reload()
    {
        Db?.Dispose();
        // 重新从配置读取连接串（如果调用方已 AppConfig.Save，这里直接读取）
        var newConn = Common.AppConfig.DbConnectionString;
        // 尝试解密（如果是加密串）
        try
        {
            // 如果连接串是 Base64 加密串（不含 server=），尝试解密
            if (!string.IsNullOrEmpty(newConn) && !newConn.Contains("server=", StringComparison.OrdinalIgnoreCase))
            {
                var decrypted = Common.SecurityHelper.AesDecrypt(newConn, Common.AppConfig.EncryptKey);
                if (!string.IsNullOrEmpty(decrypted) && decrypted.Contains("server=", StringComparison.OrdinalIgnoreCase))
                {
                    newConn = decrypted;
                }
            }
        }
        catch { /* 不是加密串则原样使用 */ }
        Init(newConn, Common.AppConfig.EnableSqlLog);
    }

    /// <summary>获取新连接的客户端（用于跨线程场景）</summary>
    public SqlSugarClient NewClient()
    {
        return new SqlSugarClient(new ConnectionConfig
        {
            ConnectionString = ConnectionString,
            DbType = DbType.MySql,
            IsAutoCloseConnection = true,
            InitKeyType = InitKeyType.Attribute
        });
    }
}
