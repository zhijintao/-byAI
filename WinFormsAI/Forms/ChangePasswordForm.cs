using WinFormsAI.Common;
using WinFormsAI.DbContext;
using WinFormsAI.Entities;

namespace WinFormsAI.Forms;

/// <summary>
/// 修改密码窗体：校验旧密码 → 新密码 → 确认密码，使用 PBKDF2-SHA256 重新加盐哈希
/// </summary>
public partial class ChangePasswordForm : Form
{
    private static readonly NLog.Logger _logger = NLog.LogManager.GetLogger("Operation");

    public ChangePasswordForm()
    {
        InitializeComponent();
        Text = "修改密码";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        AcceptButton = btnOk;
        CancelButton = btnCancel;
    }

    private void ChangePasswordForm_Load(object sender, EventArgs e)
    {
        if (Global.CurrentUser == null)
        {
            MessageBox.Show("当前无登录用户", "错误");
            Close();
            return;
        }
        lblUser.Text = Global.CurrentUser.UserName;
    }

    private void btnOk_Click(object sender, EventArgs e)
    {
        var user = Global.CurrentUser;
        if (user == null) { Close(); return; }

        string oldPwd = txtOld.Text;
        string newPwd = txtNew.Text;
        string confirm = txtConfirm.Text;

        if (string.IsNullOrEmpty(oldPwd)) { MessageBox.Show("请输入原密码"); return; }
        if (string.IsNullOrEmpty(newPwd)) { MessageBox.Show("请输入新密码"); return; }
        if (newPwd.Length < 6) { MessageBox.Show("新密码长度至少 6 位"); return; }
        if (newPwd != confirm) { MessageBox.Show("两次输入的新密码不一致"); return; }

        // 校验原密码
        if (!SecurityHelper.VerifyPassword(oldPwd, user.Salt, user.Password))
        {
            MessageBox.Show("原密码不正确", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            _logger.Warn($"[密码] 用户 {user.UserName} 修改密码失败：原密码错误");
            return;
        }

        // 重新生成盐并哈希
        string salt = SecurityHelper.GenerateSalt();
        string hash = SecurityHelper.HashPassword(newPwd, salt);

        var db = SqlSugarContext.Instance.Db;
        db.Updateable<SysUser>()
            .SetColumns(u => new SysUser { Password = hash, Salt = salt, UpdateTime = DateTime.Now })
            .Where(u => u.Id == user.Id)
            .ExecuteCommand();

        // 同步全局当前用户
        user.Password = hash;
        user.Salt = salt;

        _logger.Info($"[密码] 用户 {user.UserName} 修改密码成功");
        MessageBox.Show("密码修改成功", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnCancel_Click(object sender, EventArgs e) => Close();

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.lblTitle = new System.Windows.Forms.Label();
        this.lblUser = new System.Windows.Forms.Label();
        this.lblOld = new System.Windows.Forms.Label();
        this.txtOld = new System.Windows.Forms.TextBox();
        this.lblNew = new System.Windows.Forms.Label();
        this.txtNew = new System.Windows.Forms.TextBox();
        this.lblConfirm = new System.Windows.Forms.Label();
        this.txtConfirm = new System.Windows.Forms.TextBox();
        this.btnOk = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        this.SuspendLayout();
        //
        this.lblTitle.Text = "修改密码";
        this.lblTitle.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold);
        this.lblTitle.Location = new System.Drawing.Point(20, 15);
        this.lblTitle.AutoSize = true;
        //
        this.lblUser.Text = "当前用户：";
        this.lblUser.Location = new System.Drawing.Point(20, 55);
        this.lblUser.AutoSize = true;
        //
        this.lblOld.Text = "原密码：";
        this.lblOld.Location = new System.Drawing.Point(20, 90);
        this.lblOld.AutoSize = true;
        this.txtOld.Location = new System.Drawing.Point(100, 87);
        this.txtOld.Size = new System.Drawing.Size(200, 25);
        this.txtOld.PasswordChar = '*';
        //
        this.lblNew.Text = "新密码：";
        this.lblNew.Location = new System.Drawing.Point(20, 125);
        this.lblNew.AutoSize = true;
        this.txtNew.Location = new System.Drawing.Point(100, 122);
        this.txtNew.Size = new System.Drawing.Size(200, 25);
        this.txtNew.PasswordChar = '*';
        //
        this.lblConfirm.Text = "确认密码：";
        this.lblConfirm.Location = new System.Drawing.Point(20, 160);
        this.lblConfirm.AutoSize = true;
        this.txtConfirm.Location = new System.Drawing.Point(100, 157);
        this.txtConfirm.Size = new System.Drawing.Size(200, 25);
        this.txtConfirm.PasswordChar = '*';
        //
        this.btnOk.Text = "确定";
        this.btnOk.Location = new System.Drawing.Point(140, 200);
        this.btnOk.Size = new System.Drawing.Size(80, 30);
        this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
        //
        this.btnCancel.Text = "取消";
        this.btnCancel.Location = new System.Drawing.Point(230, 200);
        this.btnCancel.Size = new System.Drawing.Size(80, 30);
        this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(330, 250);
        this.Controls.Add(this.lblTitle);
        this.Controls.Add(this.lblUser);
        this.Controls.Add(this.lblOld);
        this.Controls.Add(this.txtOld);
        this.Controls.Add(this.lblNew);
        this.Controls.Add(this.txtNew);
        this.Controls.Add(this.lblConfirm);
        this.Controls.Add(this.txtConfirm);
        this.Controls.Add(this.btnOk);
        this.Controls.Add(this.btnCancel);
        this.Name = "ChangePasswordForm";
        this.Text = "修改密码";
        this.Load += new System.EventHandler(this.ChangePasswordForm_Load);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.ComponentModel.IContainer components;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblUser;
    private System.Windows.Forms.Label lblOld;
    private System.Windows.Forms.TextBox txtOld;
    private System.Windows.Forms.Label lblNew;
    private System.Windows.Forms.TextBox txtNew;
    private System.Windows.Forms.Label lblConfirm;
    private System.Windows.Forms.TextBox txtConfirm;
    private System.Windows.Forms.Button btnOk;
    private System.Windows.Forms.Button btnCancel;
}
