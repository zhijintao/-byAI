using WinFormsAI.DbContext;

namespace WinFormsAI.Forms;

/// <summary>
/// 登录窗体：用户名密码登录，验证成功后进入主窗体
/// </summary>
public partial class LoginForm : Sunny.UI.UIForm
{
    private static readonly NLog.Logger _logger = NLog.LogManager.GetLogger("Operation");

    public bool LoginSucceeded { get; private set; }

    public LoginForm()
    {
        InitializeComponent();
        Text = "登录 - " + Common.Global.AppTitle;
        TextAlignment = System.Drawing.StringAlignment.Center;
    }

    private void LoginForm_Load(object sender, EventArgs e)
    {
        txtUser.Text = "admin";
        txtPwd.Text = "123456";
        lblStatus.Text = "请输入用户名和密码登录";
        lblStatus.ForeColor = System.Drawing.Color.Gray;
    }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        string user = txtUser.Text.Trim();
        string pwd = txtPwd.Text;

        if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pwd))
        {
            lblStatus.Text = "用户名和密码不能为空";
            lblStatus.ForeColor = System.Drawing.Color.Red;
            return;
        }

        try
        {
            btnLogin.Enabled = false;
            lblStatus.Text = "正在验证...";
            lblStatus.ForeColor = System.Drawing.Color.Gray;
            Application.DoEvents();

            var db = SqlSugarContext.Instance.Db;
            var userEntity = db.Queryable<Entities.SysUser>()
                .Where(u => u.UserName == user && u.Status == 1)
                .First();

            if (userEntity == null)
            {
                lblStatus.Text = "用户不存在或已被禁用";
                lblStatus.ForeColor = System.Drawing.Color.Red;
                _logger.Warn($"[登录] 用户不存在: {user}");
                return;
            }

            bool ok = Common.SecurityHelper.VerifyPassword(pwd, userEntity.Salt, userEntity.Password);
            if (!ok)
            {
                lblStatus.Text = "密码错误";
                lblStatus.ForeColor = System.Drawing.Color.Red;
                _logger.Warn($"[登录] 密码错误: {user}");
                return;
            }

            // 登录成功，更新最后登录信息
            userEntity.LastLoginTime = DateTime.Now;
            userEntity.LastLoginIp = System.Net.Dns.GetHostName();
            db.Updateable(userEntity)
                .UpdateColumns(u => new { u.LastLoginTime, u.LastLoginIp })
                .ExecuteCommand();

            // 加载权限
            Common.PermissionManager.LoadUserPermissions(userEntity);

            Common.Global.CurrentUser = userEntity;
            LoginSucceeded = true;

            _logger.Info($"[登录] 用户 {user} 登录成功");
            lblStatus.Text = "登录成功，正在进入系统...";
            lblStatus.ForeColor = System.Drawing.Color.Green;

            Thread.Sleep(300);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            lblStatus.Text = "登录异常: " + ex.Message;
            lblStatus.ForeColor = System.Drawing.Color.Red;
            _logger.Error(ex, "[登录] 登录异常");
        }
        finally
        {
            btnLogin.Enabled = true;
        }
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private void txtPwd_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter) btnLogin_Click(sender, e);
    }
}
