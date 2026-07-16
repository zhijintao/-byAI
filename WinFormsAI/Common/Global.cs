using WinFormsAI.Entities;
using WinFormsAI.Plc;

namespace WinFormsAI.Common;

/// <summary>
/// 全局静态类：保存当前登录用户、权限、PLC 实例等运行时全局状态
/// </summary>
public static class Global
{
    /// <summary>当前登录用户</summary>
    public static SysUser CurrentUser { get; set; }

    /// <summary>当前用户角色编码</summary>
    public static string CurrentRoleCode { get; set; }

    /// <summary>当前用户拥有的权限编码集合</summary>
    public static HashSet<string> CurrentPermissions { get; set; } = new HashSet<string>();

    /// <summary>当前用户角色名称</summary>
    public static string CurrentRoleName { get; set; }

    /// <summary>应用启动时间</summary>
    public static DateTime AppStartTime { get; } = DateTime.Now;

    /// <summary>应用程序标题</summary>
    public const string AppTitle = "WinFormsAI 工业上位机";

    /// <summary>当前显示的主窗体引用</summary>
    public static Form MainFormInstance { get; set; }

    /// <summary>全局 PLC 通讯服务实例</summary>
    public static SiemensS7Service PlcService { get; set; }

    /// <summary>是否启用模拟数据模式</summary>
    public static bool UseMockData { get; set; } = false;

    /// <summary>判断当前用户是否拥有指定权限</summary>
    public static bool HasPermission(string permCode)
    {
        if (CurrentPermissions == null) return false;
        // 管理员直接放行
        if (string.Equals(CurrentRoleCode, "Admin", StringComparison.OrdinalIgnoreCase))
            return true;
        return CurrentPermissions.Contains(permCode);
    }

    /// <summary>登出清空</summary>
    public static void Clear()
    {
        CurrentUser = null;
        CurrentRoleCode = null;
        CurrentRoleName = null;
        CurrentPermissions = new HashSet<string>();
    }
}
