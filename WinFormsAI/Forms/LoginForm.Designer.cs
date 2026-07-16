namespace WinFormsAI.Forms;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        panelMain = new Panel();
        lblTitle = new Sunny.UI.UILabel();
        lblUser = new Sunny.UI.UILabel();
        txtUser = new Sunny.UI.UITextBox();
        lblPwd = new Sunny.UI.UILabel();
        txtPwd = new Sunny.UI.UITextBox();
        btnLogin = new Sunny.UI.UIButton();
        btnCancel = new Sunny.UI.UIButton();
        lblStatus = new Sunny.UI.UILabel();
        panelMain.SuspendLayout();
        SuspendLayout();
        // 
        // panelMain
        // 
        panelMain.BackColor = Color.White;
        panelMain.Controls.Add(lblTitle);
        panelMain.Controls.Add(lblUser);
        panelMain.Controls.Add(txtUser);
        panelMain.Controls.Add(lblPwd);
        panelMain.Controls.Add(txtPwd);
        panelMain.Controls.Add(btnLogin);
        panelMain.Controls.Add(btnCancel);
        panelMain.Controls.Add(lblStatus);
        panelMain.Dock = DockStyle.Fill;
        panelMain.Location = new Point(0, 35);
        panelMain.Name = "panelMain";
        panelMain.Size = new Size(489, 306);
        panelMain.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.BackColor = Color.Transparent;
        lblTitle.Font = new Font("微软雅黑", 16F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(80, 160, 255);
        lblTitle.Location = new Point(80, 13);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(300, 67);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "WinFormsAI 工业上位机";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblUser
        // 
        lblUser.AutoSize = true;
        lblUser.Font = new Font("微软雅黑", 10F);
        lblUser.ForeColor = Color.FromArgb(48, 48, 48);
        lblUser.Location = new Point(33, 101);
        lblUser.Name = "lblUser";
        lblUser.Size = new Size(110, 31);
        lblUser.TabIndex = 1;
        lblUser.Text = "用户名：";
        // 
        // txtUser
        // 
        txtUser.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
        txtUser.Location = new Point(150, 85);
        txtUser.Margin = new Padding(4, 5, 4, 5);
        txtUser.MinimumSize = new Size(1, 16);
        txtUser.Name = "txtUser";
        txtUser.Padding = new Padding(5);
        txtUser.ShowText = false;
        txtUser.Size = new Size(190, 56);
        txtUser.TabIndex = 2;
        txtUser.TextAlignment = ContentAlignment.MiddleLeft;
        txtUser.Watermark = "请输入用户名";
        // 
        // lblPwd
        // 
        lblPwd.AutoSize = true;
        lblPwd.Font = new Font("微软雅黑", 10F);
        lblPwd.ForeColor = Color.FromArgb(48, 48, 48);
        lblPwd.Location = new Point(47, 171);
        lblPwd.Name = "lblPwd";
        lblPwd.Size = new Size(86, 31);
        lblPwd.TabIndex = 3;
        lblPwd.Text = "密码：";
        // 
        // txtPwd
        // 
        txtPwd.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
        txtPwd.Location = new Point(150, 161);
        txtPwd.Margin = new Padding(4, 5, 4, 5);
        txtPwd.MinimumSize = new Size(1, 16);
        txtPwd.Name = "txtPwd";
        txtPwd.Padding = new Padding(5);
        txtPwd.PasswordChar = '*';
        txtPwd.ShowText = false;
        txtPwd.Size = new Size(190, 41);
        txtPwd.TabIndex = 4;
        txtPwd.TextAlignment = ContentAlignment.MiddleLeft;
        txtPwd.Watermark = "请输入密码";
        txtPwd.KeyDown += txtPwd_KeyDown;
        // 
        // btnLogin
        // 
        btnLogin.Font = new Font("微软雅黑", 10F);
        btnLogin.Location = new Point(150, 222);
        btnLogin.MinimumSize = new Size(1, 1);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(90, 35);
        btnLogin.Style = Sunny.UI.UIStyle.Custom;
        btnLogin.TabIndex = 5;
        btnLogin.Text = "登录";
        btnLogin.TipsFont = new Font("宋体", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
        btnLogin.Click += btnLogin_Click;
        // 
        // btnCancel
        // 
        btnCancel.FillColor = Color.FromArgb(140, 140, 140);
        btnCancel.FillColor2 = Color.FromArgb(140, 140, 140);
        btnCancel.FillHoverColor = Color.FromArgb(163, 163, 163);
        btnCancel.FillPressColor = Color.FromArgb(112, 112, 112);
        btnCancel.FillSelectedColor = Color.FromArgb(112, 112, 112);
        btnCancel.Font = new Font("微软雅黑", 10F);
        btnCancel.LightColor = Color.FromArgb(248, 248, 248);
        btnCancel.Location = new Point(246, 222);
        btnCancel.MinimumSize = new Size(1, 1);
        btnCancel.Name = "btnCancel";
        btnCancel.RectColor = Color.FromArgb(140, 140, 140);
        btnCancel.RectHoverColor = Color.FromArgb(163, 163, 163);
        btnCancel.RectPressColor = Color.FromArgb(112, 112, 112);
        btnCancel.RectSelectedColor = Color.FromArgb(112, 112, 112);
        btnCancel.Size = new Size(90, 35);
        btnCancel.Style = Sunny.UI.UIStyle.Custom;
        btnCancel.TabIndex = 6;
        btnCancel.Text = "退出";
        btnCancel.TipsFont = new Font("宋体", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
        btnCancel.Click += btnCancel_Click;
        // 
        // lblStatus
        // 
        lblStatus.Font = new Font("微软雅黑", 9F);
        lblStatus.ForeColor = Color.Gray;
        lblStatus.Location = new Point(80, 260);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(260, 30);
        lblStatus.TabIndex = 7;
        lblStatus.Text = "请输入用户名和密码登录";
        lblStatus.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // LoginForm
        // 
        AutoScaleMode = AutoScaleMode.None;
        BackColor = Color.White;
        ClientSize = new Size(489, 341);
        Controls.Add(panelMain);
        Name = "LoginForm";
        Text = "登录";
        ZoomScaleRect = new Rectangle(26, 26, 420, 300);
        FormClosed += LoginForm_FormClosed;
        Load += LoginForm_Load;
        panelMain.ResumeLayout(false);
        panelMain.PerformLayout();
        ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.Panel panelMain;
    private Sunny.UI.UILabel lblTitle;
    private Sunny.UI.UILabel lblUser;
    private Sunny.UI.UITextBox txtUser;
    private Sunny.UI.UILabel lblPwd;
    private Sunny.UI.UITextBox txtPwd;
    private Sunny.UI.UIButton btnLogin;
    private Sunny.UI.UIButton btnCancel;
    private Sunny.UI.UILabel lblStatus;

    private void LoginForm_FormClosed(object sender, FormClosedEventArgs e)
    {
        // 关闭即退出
    }
}
