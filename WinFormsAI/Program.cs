using WinFormsAI.Common;
using WinFormsAI.DbContext;
using WinFormsAI.Forms;

namespace WinFormsAI;

/// <summary>
/// 应用程序入口
/// 启动流程：
///   1) 加载 appsettings.json
///   2) 配置 NLog（注入数据库连接串到 GDC）
///   3) 初始化数据库（自动建库/建表/插入种子数据）
///   4) 显示登录窗体（admin/123456）
///   5) 登录成功后启动主窗体（MDI 容器）
///   6) 捕获全局未处理异常并写入 NLog
/// </summary>
internal static class Program
{
    private static readonly NLog.Logger _logger = NLog.LogManager.GetLogger("Operation");

    [STAThread]
    static void Main()
    {
        // 高 DPI 支持
        ApplicationConfiguration.Initialize();

        // 全局异常捕获
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += Application_ThreadException;
        AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

        try
        {
            // 1) 加载配置
            AppConfig.Load();
            _logger.Info("[启动] 应用配置加载完成。");

            // 2) 配置 NLog 的 GDC 变量（数据库连接串、操作员）
            //    数据库连接串若为加密形式，先解密
            string dbConn = ResolveDbConnectionString(AppConfig.DbConnectionString);
            NLog.GlobalDiagnosticsContext.Set("DbLogConnStr", dbConn);
            NLog.GlobalDiagnosticsContext.Set("Operator", "system");
            _logger.Info("[启动] NLog 配置完成。");

            // 3) 初始化数据库（自动建库 + 建表 + 种子数据）
            bool ok = DbInitializer.Initialize(dbConn, AppConfig.AutoCreateTable);
            if (!ok)
            {
                _logger.Error("[启动] 数据库初始化失败，请检查连接串与 MySQL 服务。");
                if (MessageBox.Show(
                        "数据库初始化失败，是否打开系统设置？\r\n\r\n" +
                        "点击“是”打开设置窗体修改数据库连接；点击“否”退出程序。",
                        "数据库错误", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.Yes)
                {
                    using var f = new SettingsForm();
                    f.ShowDialog();
                }
                return;
            }

            // 4) 显示登录窗体
            using (var login = new LoginForm())
            {
                if (login.ShowDialog() != DialogResult.OK)
                {
                    _logger.Info("[启动] 用户取消登录，程序退出。");
                    return;
                }
            }

            // 5) 启动主窗体
            _logger.Info($"[启动] 用户 {Global.CurrentUser?.UserName} 登录成功，进入主界面。");
            Application.Run(new MainForm());
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "[启动] 程序启动异常：" + ex.Message);
            MessageBox.Show("程序启动异常：" + ex.Message + "\r\n\r\n" + ex.StackTrace,
                "致命错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            // 程序退出前 flush 日志
            NLog.LogManager.Shutdown();
        }
    }

    /// <summary>
    /// 解析数据库连接字符串：若为加密形式则解密，否则原样返回
    /// </summary>
    private static string ResolveDbConnectionString(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return raw;
        // 简单判断：包含 server= 视为明文
        if (raw.Contains("server=", StringComparison.OrdinalIgnoreCase) ||
            raw.Contains("Server=", StringComparison.OrdinalIgnoreCase))
            return raw;
        // 否则尝试解密
        try
        {
            string decrypted = SecurityHelper.AesDecrypt(raw, AppConfig.EncryptKey);
            if (!string.IsNullOrEmpty(decrypted) &&
                (decrypted.Contains("server=", StringComparison.OrdinalIgnoreCase) ||
                 decrypted.Contains("Server=", StringComparison.OrdinalIgnoreCase)))
                return decrypted;
        }
        catch { /* 解密失败返回原值 */ }
        return raw;
    }

    /// <summary>UI 线程未处理异常</summary>
    private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
    {
        try
        {
            NLog.LogManager.GetLogger("Exception").Error(e.Exception,
                $"[UI异常] {e.Exception.Message}\r\n{e.Exception.StackTrace}");
        }
        catch { }
        MessageBox.Show($"程序发生未处理异常：\r\n{e.Exception.Message}\r\n\r\n{e.Exception.StackTrace}",
            "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    /// <summary>非 UI 线程未处理异常</summary>
    private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        try
        {
            var ex = e.ExceptionObject as Exception;
            NLog.LogManager.GetLogger("Exception").Error(ex,
                $"[非UI异常] IsTerminating={e.IsTerminating} {(ex == null ? e.ExceptionObject?.ToString() : ex.Message)}\r\n" +
                $"{(ex == null ? "" : ex.StackTrace)}");
        }
        catch { }
    }
}
