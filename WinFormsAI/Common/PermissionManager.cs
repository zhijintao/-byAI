using SqlSugar;
using WinFormsAI.DbContext;
using WinFormsAI.Entities;

namespace WinFormsAI.Common;

/// <summary>
/// 权限管理器：负责加载权限、应用权限到窗体控件
/// </summary>
public static class PermissionManager
{
    private static readonly NLog.Logger _logger = NLog.LogManager.GetLogger("Operation");

    /// <summary>
    /// 根据用户角色加载权限到 Global
    /// </summary>
    public static void LoadUserPermissions(SysUser user)
    {
        try
        {
            var db = SqlSugarContext.Instance.Db;
            var role = db.Queryable<SysRole>().InSingle(user.RoleId);
            if (role == null) return;

            Global.CurrentRoleCode = role.RoleCode;
            Global.CurrentRoleName = role.RoleName;

            // 管理员拥有所有权限
            if (role.RoleCode == "Admin")
            {
                Global.CurrentPermissions = new HashSet<string>(
                    db.Queryable<SysPermission>().Select(p => p.PermCode).ToList());
                _logger.Info($"[权限] 用户 {user.UserName}({role.RoleName}) 加载全部权限 {Global.CurrentPermissions.Count} 项。");
                return;
            }

            // 查询角色关联权限
            var permCodes = db.Queryable<SysPermission>()
                .InnerJoin<SysRolePermission>((p, rp) => p.Id == rp.PermissionId)
                .Where((p, rp) => rp.RoleId == role.Id && p.Status == 1)
                .Select((p, rp) => p.PermCode)
                .ToList();

            Global.CurrentPermissions = new HashSet<string>(permCodes);
            _logger.Info($"[权限] 用户 {user.UserName}({role.RoleName}) 加载权限 {permCodes.Count} 项。");
        }
        catch (Exception ex)
        {
            _logger.Error(ex, $"[权限] 加载权限失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 将权限规则应用到窗体的菜单和按钮上
    /// 约定：控件的 Tag 属性存放权限编码字符串
    /// </summary>
    public static void ApplyToForm(Form form)
    {
        if (form == null) return;
        ApplyToControl(form);
    }

    /// <summary>递归应用权限到控件</summary>
    private static void ApplyToControl(Control control)
    {
        foreach (Control c in control.Controls)
        {
            // 处理菜单项
            if (c is ToolStrip toolStrip)
            {
                ApplyToToolStrip(toolStrip.Items);
                continue;
            }

            // 处理普通按钮/控件：通过 Tag 判断权限
            if (c.Tag is string tagStr && !string.IsNullOrEmpty(tagStr) && tagStr.StartsWith("perm:"))
            {
                string permCode = tagStr.Substring(5);
                bool hasPerm = Global.HasPermission(permCode);
                if (c is ButtonBase btn)
                {
                    btn.Enabled = hasPerm;
                    btn.Visible = hasPerm;
                }
                else
                {
                    c.Visible = hasPerm;
                }
            }

            // 递归处理子控件
            if (c.HasChildren)
                ApplyToControl(c);
        }
    }

    /// <summary>应用权限到菜单项</summary>
    private static void ApplyToToolStrip(ToolStripItemCollection items)
    {
        foreach (ToolStripItem item in items)
        {
            if (item.Tag is string tagStr && tagStr.StartsWith("perm:"))
            {
                string permCode = tagStr.Substring(5);
                bool hasPerm = Global.HasPermission(permCode);
                item.Visible = hasPerm;
                item.Enabled = hasPerm;
            }

            // 递归下拉菜单
            if (item is ToolStripDropDownItem dropDown)
            {
                ApplyToToolStrip(dropDown.DropDownItems);
            }
        }
    }

    /// <summary>获取所有权限列表（用于角色权限配置）</summary>
    public static List<SysPermission> GetAllPermissions()
    {
        return SqlSugarContext.Instance.Db
            .Queryable<SysPermission>()
            .OrderBy(p => p.Sort)
            .ToList();
    }

    /// <summary>获取指定角色的权限ID列表</summary>
    public static List<int> GetRolePermissionIds(int roleId)
    {
        return SqlSugarContext.Instance.Db
            .Queryable<SysRolePermission>()
            .Where(rp => rp.RoleId == roleId)
            .Select(rp => rp.PermissionId)
            .ToList();
    }
}
