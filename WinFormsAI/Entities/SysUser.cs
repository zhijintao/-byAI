using SqlSugar;

namespace WinFormsAI.Entities;

/// <summary>
/// 系统用户实体
/// </summary>
[SugarTable("sys_user")]
public class SysUser
{
    /// <summary>主键ID</summary>
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
    public int Id { get; set; }

    /// <summary>登录账号（唯一）</summary>
    [SugarColumn(ColumnName = "user_name", Length = 50, IsNullable = false)]
    public string UserName { get; set; }

    /// <summary>登录密码（SHA256+盐）</summary>
    [SugarColumn(ColumnName = "password", Length = 128, IsNullable = false)]
    public string Password { get; set; }

    /// <summary>密码盐</summary>
    [SugarColumn(ColumnName = "salt", Length = 32, IsNullable = false)]
    public string Salt { get; set; }

    /// <summary>真实姓名</summary>
    [SugarColumn(ColumnName = "real_name", Length = 50, IsNullable = true)]
    public string RealName { get; set; }

    /// <summary>角色ID（关联 sys_role）</summary>
    [SugarColumn(ColumnName = "role_id", IsNullable = false)]
    public int RoleId { get; set; }

    /// <summary>电话</summary>
    [SugarColumn(ColumnName = "phone", Length = 20, IsNullable = true)]
    public string Phone { get; set; }

    /// <summary>邮箱</summary>
    [SugarColumn(ColumnName = "email", Length = 100, IsNullable = true)]
    public string Email { get; set; }

    /// <summary>状态：0 禁用 1 启用</summary>
    [SugarColumn(ColumnName = "status", IsNullable = false)]
    public int Status { get; set; } = 1;

    /// <summary>最后登录时间</summary>
    [SugarColumn(ColumnName = "last_login_time", IsNullable = true)]
    public DateTime? LastLoginTime { get; set; }

    /// <summary>最后登录IP</summary>
    [SugarColumn(ColumnName = "last_login_ip", Length = 50, IsNullable = true)]
    public string LastLoginIp { get; set; }

    /// <summary>创建时间</summary>
    [SugarColumn(ColumnName = "create_time", IsNullable = false)]
    public DateTime CreateTime { get; set; } = DateTime.Now;

    /// <summary>更新时间</summary>
    [SugarColumn(ColumnName = "update_time", IsNullable = true)]
    public DateTime? UpdateTime { get; set; }

    /// <summary>备注</summary>
    [SugarColumn(ColumnName = "remark", Length = 200, IsNullable = true)]
    public string Remark { get; set; }

    [SugarColumn(IsIgnore = true)]
    public string RoleName { get; set; }
}
