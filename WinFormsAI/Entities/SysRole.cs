using SqlSugar;

namespace WinFormsAI.Entities;

/// <summary>
/// 角色表（管理员/工程师/操作员）
/// </summary>
[SugarTable("sys_role")]
public class SysRole
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
    public int Id { get; set; }

    /// <summary>角色编码（Admin/Engineer/Operator）</summary>
    [SugarColumn(ColumnName = "role_code", Length = 50, IsNullable = false)]
    public string RoleCode { get; set; }

    /// <summary>角色名称</summary>
    [SugarColumn(ColumnName = "role_name", Length = 50, IsNullable = false)]
    public string RoleName { get; set; }

    /// <summary>0 禁用 1 启用</summary>
    [SugarColumn(ColumnName = "status", IsNullable = false)]
    public int Status { get; set; } = 1;

    /// <summary>排序</summary>
    [SugarColumn(ColumnName = "sort", IsNullable = false)]
    public int Sort { get; set; }

    [SugarColumn(ColumnName = "create_time", IsNullable = false)]
    public DateTime CreateTime { get; set; } = DateTime.Now;

    [SugarColumn(ColumnName = "remark", Length = 200, IsNullable = true)]
    public string Remark { get; set; }
}

/// <summary>
/// 权限表：菜单/按钮级权限
/// </summary>
[SugarTable("sys_permission")]
public class SysPermission
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
    public int Id { get; set; }

    /// <summary>父权限ID（0为根）</summary>
    [SugarColumn(ColumnName = "parent_id", IsNullable = false)]
    public int ParentId { get; set; } = 0;

    /// <summary>权限编码（如 menu_recipe, btn_recipe_download）</summary>
    [SugarColumn(ColumnName = "perm_code", Length = 80, IsNullable = false)]
    public string PermCode { get; set; }

    /// <summary>权限名称</summary>
    [SugarColumn(ColumnName = "perm_name", Length = 80, IsNullable = false)]
    public string PermName { get; set; }

    /// <summary>类型：1 菜单 2 按钮</summary>
    [SugarColumn(ColumnName = "perm_type", IsNullable = false)]
    public int PermType { get; set; }

    /// <summary>排序</summary>
    [SugarColumn(ColumnName = "sort", IsNullable = false)]
    public int Sort { get; set; }

    /// <summary>状态：0 禁用 1 启用</summary>
    [SugarColumn(ColumnName = "status", IsNullable = false)]
    public int Status { get; set; } = 1;
}

/// <summary>
/// 角色-权限关联表
/// </summary>
[SugarTable("sys_role_permission")]
public class SysRolePermission
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
    public int Id { get; set; }

    [SugarColumn(ColumnName = "role_id", IsNullable = false)]
    public int RoleId { get; set; }

    [SugarColumn(ColumnName = "permission_id", IsNullable = false)]
    public int PermissionId { get; set; }
}
