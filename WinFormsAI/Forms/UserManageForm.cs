using SqlSugar;
using WinFormsAI.Common;
using WinFormsAI.DbContext;
using WinFormsAI.Entities;

namespace WinFormsAI.Forms;

/// <summary>
/// 用户管理窗体：用户增删改、角色分配、启用/禁用
/// </summary>
public partial class UserManageForm : Form
{
    private static readonly NLog.Logger _logger = NLog.LogManager.GetLogger("Operation");
    private List<SysRole> _roles;

    public UserManageForm()
    {
        InitializeComponent();
        Text = "用户管理";
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
    }

    private void UserManageForm_Load(object sender, EventArgs e)
    {
        btnAdd.Tag = "perm:btn_user_manage";
        btnReset.Tag = "perm:btn_user_manage";
        btnDelete.Tag = "perm:btn_user_manage";
        PermissionManager.ApplyToForm(this);

        _roles = SqlSugarContext.Instance.Db.Queryable<SysRole>().OrderBy(r => r.Sort).ToList();
        cmbRole.DataSource = _roles;
        cmbRole.DisplayMember = "RoleName";
        cmbRole.ValueMember = "Id";

        LoadUsers();
    }

    private void LoadUsers()
    {
        var db = SqlSugarContext.Instance.Db;
        var list = db.Queryable<SysUser>()
            .LeftJoin<SysRole>((u, r) => u.RoleId == r.Id)
            .Select((u, r) => new SysUser
            {
                Id = u.Id, UserName = u.UserName, RealName = u.RealName, RoleId = u.RoleId,
                Phone = u.Phone, Email = u.Email, Status = u.Status,
                LastLoginTime = u.LastLoginTime, CreateTime = u.CreateTime, Remark = u.Remark,
                RoleName = r.RoleName
            })
            .OrderBy(u => u.Id)
            .ToList();
        dgv.AutoGenerateColumns = false;
        dgv.DataSource = list;
    }

    private void dgv_SelectionChanged(object sender, EventArgs e)
    {
        if (dgv.CurrentRow?.DataBoundItem is SysUser u)
        {
            txtUserName.Text = u.UserName;
            txtRealName.Text = u.RealName;
            txtPhone.Text = u.Phone;
            txtEmail.Text = u.Email;
            cmbRole.SelectedValue = u.RoleId;
            chkStatus.Checked = u.Status == 1;
            txtRemark.Text = u.Remark;
            lblIdValue.Text = u.Id.ToString();
        }
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtUserName.Text)) { MessageBox.Show("请输入用户名"); return; }
        var db = SqlSugarContext.Instance.Db;
        if (db.Queryable<SysUser>().Any(u => u.UserName == txtUserName.Text.Trim()))
        { MessageBox.Show("用户名已存在"); return; }

        string salt = SecurityHelper.GenerateSalt();
        string defaultPwd = "123456";
        var u = new SysUser
        {
            UserName = txtUserName.Text.Trim(),
            Password = SecurityHelper.HashPassword(defaultPwd, salt),
            Salt = salt,
            RealName = txtRealName.Text.Trim(),
            RoleId = (int)cmbRole.SelectedValue,
            Phone = txtPhone.Text.Trim(),
            Email = txtEmail.Text.Trim(),
            Status = chkStatus.Checked ? 1 : 0,
            CreateTime = DateTime.Now,
            Remark = txtRemark.Text.Trim()
        };
        var id = db.Insertable(u).ExecuteReturnIdentity();
        _logger.Info($"[用户] 新增用户 {u.UserName} id={id}，默认密码 {defaultPwd}");
        MessageBox.Show($"新增成功，初始密码：{defaultPwd}", "提示");
        LoadUsers();
    }

    private void btnUpdate_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(lblIdValue.Text, out int id) || id <= 0) { MessageBox.Show("请选择用户"); return; }
        var db = SqlSugarContext.Instance.Db;
        var u = db.Queryable<SysUser>().InSingle(id);
        u.RealName = txtRealName.Text.Trim();
        u.RoleId = (int)cmbRole.SelectedValue;
        u.Phone = txtPhone.Text.Trim();
        u.Email = txtEmail.Text.Trim();
        u.Status = chkStatus.Checked ? 1 : 0;
        u.UpdateTime = DateTime.Now;
        u.Remark = txtRemark.Text.Trim();
        db.Updateable(u).ExecuteCommand();
        _logger.Info($"[用户] 修改用户 id={id}");
        LoadUsers();
    }

    private void btnReset_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(lblIdValue.Text, out int id) || id <= 0) { MessageBox.Show("请选择用户"); return; }
        if (MessageBox.Show("确定重置该用户密码为 123456？", "确认", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        var db = SqlSugarContext.Instance.Db;
        var u = db.Queryable<SysUser>().InSingle(id);
        u.Salt = SecurityHelper.GenerateSalt();
        u.Password = SecurityHelper.HashPassword("123456", u.Salt);
        db.Updateable(u).UpdateColumns(x => new { x.Password, x.Salt }).ExecuteCommand();
        _logger.Info($"[用户] 重置密码 id={id}");
        MessageBox.Show("密码已重置为 123456");
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(lblIdValue.Text, out int id) || id <= 0) { MessageBox.Show("请选择用户"); return; }
        if (id == Global.CurrentUser?.Id) { MessageBox.Show("不能删除当前登录用户"); return; }
        if (MessageBox.Show("确定删除该用户？", "确认", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        SqlSugarContext.Instance.Db.Deleteable<SysUser>().Where(u => u.Id == id).ExecuteCommand();
        _logger.Info($"[用户] 删除用户 id={id}");
        LoadUsers();
    }
}
