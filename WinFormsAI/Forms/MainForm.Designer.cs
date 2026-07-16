namespace WinFormsAI.Forms;

partial class MainForm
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
        components = new System.ComponentModel.Container();
        menuStrip1 = new MenuStrip();
        miSystem = new ToolStripMenuItem();
        miChangePwd = new ToolStripMenuItem();
        miReconnectPlc = new ToolStripMenuItem();
        miToggleMockData = new ToolStripMenuItem();
        tsmiSep1 = new ToolStripSeparator();
        miLogout = new ToolStripMenuItem();
        miExit = new ToolStripMenuItem();
        miMonitor = new ToolStripMenuItem();
        miDashboard = new ToolStripMenuItem();
        miRealtime = new ToolStripMenuItem();
        miHistory = new ToolStripMenuItem();
        miData = new ToolStripMenuItem();
        miRecipe = new ToolStripMenuItem();
        miAlarm = new ToolStripMenuItem();
        miManage = new ToolStripMenuItem();
        miUser = new ToolStripMenuItem();
        miSettings = new ToolStripMenuItem();
        statusStrip1 = new StatusStrip();
        tslUser = new ToolStripStatusLabel();
        tslPlc = new ToolStripStatusLabel();
        tslTime = new ToolStripStatusLabel();
        splitMain = new SplitContainer();
        navPanel = new Panel();
        btnSettings = new Button();
        btnUser = new Button();
        btnAlarm = new Button();
        btnRecipe = new Button();
        btnHistory = new Button();
        btnRealtime = new Button();
        btnDashboard = new Button();
        navTitle = new Label();
        navLogo = new Panel();
        contentPanel = new Panel();
        lblPlcLed = new Panel();
        tmrClock = new System.Windows.Forms.Timer(components);
        menuStrip1.SuspendLayout();
        statusStrip1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        splitMain.Panel1.SuspendLayout();
        splitMain.Panel2.SuspendLayout();
        splitMain.SuspendLayout();
        navPanel.SuspendLayout();
        contentPanel.SuspendLayout();
        SuspendLayout();
        // 
        // menuStrip1
        // 
        menuStrip1.BackColor = Color.FromArgb(20, 30, 50);
        menuStrip1.Font = new Font("微软雅黑", 9.5F);
        menuStrip1.ForeColor = Color.LightSkyBlue;
        menuStrip1.ImageScalingSize = new Size(28, 28);
        menuStrip1.Items.AddRange(new ToolStripItem[] { miSystem, miMonitor, miData, miManage });
        menuStrip1.Location = new Point(0, 0);
        menuStrip1.Name = "menuStrip1";
        menuStrip1.Padding = new Padding(5, 2, 0, 2);
        menuStrip1.Size = new Size(2027, 38);
        menuStrip1.TabIndex = 0;
        // 
        // miSystem
        // 
        miSystem.DropDownItems.AddRange(new ToolStripItem[] { miChangePwd, miReconnectPlc, miToggleMockData, tsmiSep1, miLogout, miExit });
        miSystem.ForeColor = Color.LightSkyBlue;
        miSystem.Name = "miSystem";
        miSystem.Size = new Size(106, 34);
        miSystem.Text = "系统(&S)";
        // 
        // miChangePwd
        // 
        miChangePwd.Name = "miChangePwd";
        miChangePwd.Size = new Size(269, 40);
        miChangePwd.Text = "修改密码";
        miChangePwd.Click += miChangePwd_Click;
        // 
        // miReconnectPlc
        // 
        miReconnectPlc.Name = "miReconnectPlc";
        miReconnectPlc.Size = new Size(269, 40);
        miReconnectPlc.Text = "重连 PLC";
        miReconnectPlc.Click += miReconnectPlc_Click;
        // 
        // miToggleMockData
        // 
        miToggleMockData.Name = "miToggleMockData";
        miToggleMockData.Size = new Size(269, 40);
        miToggleMockData.Text = "启用模拟数据";
        miToggleMockData.Click += miToggleMockData_Click;
        // 
        // tsmiSep1
        // 
        tsmiSep1.Name = "tsmiSep1";
        tsmiSep1.Size = new Size(266, 6);
        // 
        // miLogout
        // 
        miLogout.Name = "miLogout";
        miLogout.Size = new Size(269, 40);
        miLogout.Text = "注销登录";
        miLogout.Click += miLogout_Click;
        // 
        // miExit
        // 
        miExit.Name = "miExit";
        miExit.Size = new Size(269, 40);
        miExit.Text = "退出系统";
        miExit.Click += miExit_Click;
        // 
        // miMonitor
        // 
        miMonitor.DropDownItems.AddRange(new ToolStripItem[] { miDashboard, miRealtime, miHistory });
        miMonitor.ForeColor = Color.LightSkyBlue;
        miMonitor.Name = "miMonitor";
        miMonitor.Size = new Size(115, 34);
        miMonitor.Tag = "";
        miMonitor.Text = "监控(&M)";
        // 
        // miDashboard
        // 
        miDashboard.Name = "miDashboard";
        miDashboard.Size = new Size(223, 40);
        miDashboard.Tag = "perm:menu_dashboard";
        miDashboard.Text = "大屏看板";
        miDashboard.Click += miDashboard_Click;
        // 
        // miRealtime
        // 
        miRealtime.Name = "miRealtime";
        miRealtime.Size = new Size(223, 40);
        miRealtime.Tag = "perm:menu_realtime";
        miRealtime.Text = "实时趋势";
        miRealtime.Click += miRealtime_Click;
        // 
        // miHistory
        // 
        miHistory.Name = "miHistory";
        miHistory.Size = new Size(223, 40);
        miHistory.Tag = "perm:menu_history";
        miHistory.Text = "历史查询";
        miHistory.Click += miHistory_Click;
        // 
        // miData
        // 
        miData.DropDownItems.AddRange(new ToolStripItem[] { miRecipe, miAlarm });
        miData.ForeColor = Color.LightSkyBlue;
        miData.Name = "miData";
        miData.Size = new Size(111, 34);
        miData.Text = "数据(&D)";
        // 
        // miRecipe
        // 
        miRecipe.Name = "miRecipe";
        miRecipe.Size = new Size(223, 40);
        miRecipe.Tag = "perm:menu_recipe";
        miRecipe.Text = "配方管理";
        miRecipe.Click += miRecipe_Click;
        // 
        // miAlarm
        // 
        miAlarm.Name = "miAlarm";
        miAlarm.Size = new Size(223, 40);
        miAlarm.Tag = "perm:menu_alarm";
        miAlarm.Text = "报警管理";
        miAlarm.Click += miAlarm_Click;
        // 
        // miManage
        // 
        miManage.DropDownItems.AddRange(new ToolStripItem[] { miUser, miSettings });
        miManage.ForeColor = Color.LightSkyBlue;
        miManage.Name = "miManage";
        miManage.Size = new Size(110, 34);
        miManage.Text = "管理(&G)";
        // 
        // miUser
        // 
        miUser.Name = "miUser";
        miUser.Size = new Size(223, 40);
        miUser.Tag = "perm:menu_user";
        miUser.Text = "用户管理";
        miUser.Click += miUser_Click;
        // 
        // miSettings
        // 
        miSettings.Name = "miSettings";
        miSettings.Size = new Size(223, 40);
        miSettings.Tag = "perm:menu_settings";
        miSettings.Text = "系统设置";
        miSettings.Click += miSettings_Click;
        // 
        // statusStrip1
        // 
        statusStrip1.BackColor = Color.FromArgb(20, 30, 50);
        statusStrip1.ForeColor = Color.LightSkyBlue;
        statusStrip1.ImageScalingSize = new Size(28, 28);
        statusStrip1.Items.AddRange(new ToolStripItem[] { tslUser, tslPlc, tslTime });
        statusStrip1.Location = new Point(0, 1058);
        statusStrip1.Name = "statusStrip1";
        statusStrip1.Padding = new Padding(5, 2, 10, 2);
        statusStrip1.Size = new Size(2027, 37);
        statusStrip1.TabIndex = 2;
        // 
        // tslUser
        // 
        tslUser.Font = new Font("微软雅黑", 9F);
        tslUser.Margin = new Padding(5, 3, 15, 2);
        tslUser.Name = "tslUser";
        tslUser.Size = new Size(75, 28);
        tslUser.Text = "用户：";
        // 
        // tslPlc
        // 
        tslPlc.Alignment = ToolStripItemAlignment.Right;
        tslPlc.Font = new Font("微软雅黑", 9F);
        tslPlc.Margin = new Padding(5, 3, 15, 2);
        tslPlc.Name = "tslPlc";
        tslPlc.Size = new Size(134, 28);
        tslPlc.Text = "PLC：未连接";
        // 
        // tslTime
        // 
        tslTime.Font = new Font("微软雅黑", 9F);
        tslTime.Margin = new Padding(5, 3, 5, 2);
        tslTime.Name = "tslTime";
        tslTime.Size = new Size(54, 28);
        tslTime.Text = "时间";
        tslTime.TextAlign = ContentAlignment.MiddleRight;
        // 
        // splitMain
        // 
        splitMain.Dock = DockStyle.Fill;
        splitMain.Location = new Point(0, 38);
        splitMain.Name = "splitMain";
        // 
        // splitMain.Panel1
        // 
        splitMain.Panel1.BackColor = Color.FromArgb(15, 25, 45);
        splitMain.Panel1.Controls.Add(navPanel);
        // 
        // splitMain.Panel2
        // 
        splitMain.Panel2.Controls.Add(contentPanel);
        splitMain.Size = new Size(2027, 1020);
        splitMain.SplitterDistance = 231;
        splitMain.SplitterWidth = 3;
        splitMain.TabIndex = 3;
        // 
        // navPanel
        // 
        navPanel.BackColor = Color.FromArgb(15, 25, 45);
        navPanel.Controls.Add(btnSettings);
        navPanel.Controls.Add(btnUser);
        navPanel.Controls.Add(btnAlarm);
        navPanel.Controls.Add(btnRecipe);
        navPanel.Controls.Add(btnHistory);
        navPanel.Controls.Add(btnRealtime);
        navPanel.Controls.Add(btnDashboard);
        navPanel.Controls.Add(navTitle);
        navPanel.Controls.Add(navLogo);
        navPanel.Dock = DockStyle.Fill;
        navPanel.Location = new Point(0, 0);
        navPanel.Name = "navPanel";
        navPanel.Size = new Size(231, 1020);
        navPanel.TabIndex = 0;
        // 
        // btnSettings
        // 
        btnSettings.BackColor = Color.Transparent;
        btnSettings.FlatAppearance.BorderColor = Color.FromArgb(50, 100, 180);
        btnSettings.FlatAppearance.BorderSize = 0;
        btnSettings.FlatAppearance.MouseDownBackColor = Color.FromArgb(60, 100, 160);
        btnSettings.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 55, 95);
        btnSettings.FlatStyle = FlatStyle.Flat;
        btnSettings.Font = new Font("微软雅黑", 11.5F);
        btnSettings.ForeColor = Color.LightGray;
        btnSettings.Location = new Point(10, 493);
        btnSettings.Name = "btnSettings";
        btnSettings.Size = new Size(200, 52);
        btnSettings.TabIndex = 8;
        btnSettings.Tag = "perm:menu_settings";
        btnSettings.Text = "    系统设置";
        btnSettings.TextAlign = ContentAlignment.MiddleLeft;
        btnSettings.UseVisualStyleBackColor = false;
        btnSettings.Click += miSettings_Click;
        btnSettings.MouseEnter += navButton_MouseEnter;
        btnSettings.MouseLeave += navButton_MouseLeave;
        // 
        // btnUser
        // 
        btnUser.BackColor = Color.Transparent;
        btnUser.FlatAppearance.BorderColor = Color.FromArgb(50, 100, 180);
        btnUser.FlatAppearance.BorderSize = 0;
        btnUser.FlatAppearance.MouseDownBackColor = Color.FromArgb(60, 100, 160);
        btnUser.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 55, 95);
        btnUser.FlatStyle = FlatStyle.Flat;
        btnUser.Font = new Font("微软雅黑", 11.5F);
        btnUser.ForeColor = Color.LightGray;
        btnUser.Location = new Point(10, 435);
        btnUser.Name = "btnUser";
        btnUser.Size = new Size(200, 52);
        btnUser.TabIndex = 7;
        btnUser.Tag = "perm:menu_user";
        btnUser.Text = "    用户管理";
        btnUser.TextAlign = ContentAlignment.MiddleLeft;
        btnUser.UseVisualStyleBackColor = false;
        btnUser.Click += miUser_Click;
        btnUser.MouseEnter += navButton_MouseEnter;
        btnUser.MouseLeave += navButton_MouseLeave;
        // 
        // btnAlarm
        // 
        btnAlarm.BackColor = Color.Transparent;
        btnAlarm.FlatAppearance.BorderColor = Color.FromArgb(50, 100, 180);
        btnAlarm.FlatAppearance.BorderSize = 0;
        btnAlarm.FlatAppearance.MouseDownBackColor = Color.FromArgb(60, 100, 160);
        btnAlarm.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 55, 95);
        btnAlarm.FlatStyle = FlatStyle.Flat;
        btnAlarm.Font = new Font("微软雅黑", 11.5F);
        btnAlarm.ForeColor = Color.LightGray;
        btnAlarm.Location = new Point(10, 377);
        btnAlarm.Name = "btnAlarm";
        btnAlarm.Size = new Size(200, 52);
        btnAlarm.TabIndex = 6;
        btnAlarm.Tag = "perm:menu_alarm";
        btnAlarm.Text = "    报警管理";
        btnAlarm.TextAlign = ContentAlignment.MiddleLeft;
        btnAlarm.UseVisualStyleBackColor = false;
        btnAlarm.Click += miAlarm_Click;
        btnAlarm.MouseEnter += navButton_MouseEnter;
        btnAlarm.MouseLeave += navButton_MouseLeave;
        // 
        // btnRecipe
        // 
        btnRecipe.BackColor = Color.Transparent;
        btnRecipe.FlatAppearance.BorderColor = Color.FromArgb(50, 100, 180);
        btnRecipe.FlatAppearance.BorderSize = 0;
        btnRecipe.FlatAppearance.MouseDownBackColor = Color.FromArgb(60, 100, 160);
        btnRecipe.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 55, 95);
        btnRecipe.FlatStyle = FlatStyle.Flat;
        btnRecipe.Font = new Font("微软雅黑", 11.5F);
        btnRecipe.ForeColor = Color.LightGray;
        btnRecipe.Location = new Point(10, 319);
        btnRecipe.Name = "btnRecipe";
        btnRecipe.Size = new Size(200, 52);
        btnRecipe.TabIndex = 5;
        btnRecipe.Tag = "perm:menu_recipe";
        btnRecipe.Text = "    配方管理";
        btnRecipe.TextAlign = ContentAlignment.MiddleLeft;
        btnRecipe.UseVisualStyleBackColor = false;
        btnRecipe.Click += miRecipe_Click;
        btnRecipe.MouseEnter += navButton_MouseEnter;
        btnRecipe.MouseLeave += navButton_MouseLeave;
        // 
        // btnHistory
        // 
        btnHistory.BackColor = Color.Transparent;
        btnHistory.FlatAppearance.BorderColor = Color.FromArgb(50, 100, 180);
        btnHistory.FlatAppearance.BorderSize = 0;
        btnHistory.FlatAppearance.MouseDownBackColor = Color.FromArgb(60, 100, 160);
        btnHistory.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 55, 95);
        btnHistory.FlatStyle = FlatStyle.Flat;
        btnHistory.Font = new Font("微软雅黑", 11.5F);
        btnHistory.ForeColor = Color.LightGray;
        btnHistory.Location = new Point(10, 261);
        btnHistory.Name = "btnHistory";
        btnHistory.Size = new Size(200, 52);
        btnHistory.TabIndex = 4;
        btnHistory.Tag = "perm:menu_history";
        btnHistory.Text = "    历史查询";
        btnHistory.TextAlign = ContentAlignment.MiddleLeft;
        btnHistory.UseVisualStyleBackColor = false;
        btnHistory.Click += miHistory_Click;
        btnHistory.MouseEnter += navButton_MouseEnter;
        btnHistory.MouseLeave += navButton_MouseLeave;
        // 
        // btnRealtime
        // 
        btnRealtime.BackColor = Color.Transparent;
        btnRealtime.FlatAppearance.BorderColor = Color.FromArgb(50, 100, 180);
        btnRealtime.FlatAppearance.BorderSize = 0;
        btnRealtime.FlatAppearance.MouseDownBackColor = Color.FromArgb(60, 100, 160);
        btnRealtime.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 55, 95);
        btnRealtime.FlatStyle = FlatStyle.Flat;
        btnRealtime.Font = new Font("微软雅黑", 11.5F);
        btnRealtime.ForeColor = Color.LightGray;
        btnRealtime.Location = new Point(10, 203);
        btnRealtime.Name = "btnRealtime";
        btnRealtime.Size = new Size(200, 52);
        btnRealtime.TabIndex = 3;
        btnRealtime.Tag = "perm:menu_realtime";
        btnRealtime.Text = "    实时趋势";
        btnRealtime.TextAlign = ContentAlignment.MiddleLeft;
        btnRealtime.UseVisualStyleBackColor = false;
        btnRealtime.Click += miRealtime_Click;
        btnRealtime.MouseEnter += navButton_MouseEnter;
        btnRealtime.MouseLeave += navButton_MouseLeave;
        // 
        // btnDashboard
        // 
        btnDashboard.BackColor = Color.Transparent;
        btnDashboard.FlatAppearance.BorderColor = Color.FromArgb(50, 100, 180);
        btnDashboard.FlatAppearance.BorderSize = 0;
        btnDashboard.FlatAppearance.MouseDownBackColor = Color.FromArgb(60, 100, 160);
        btnDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 55, 95);
        btnDashboard.FlatStyle = FlatStyle.Flat;
        btnDashboard.Font = new Font("微软雅黑", 11.5F);
        btnDashboard.ForeColor = Color.LightGray;
        btnDashboard.Location = new Point(10, 145);
        btnDashboard.Name = "btnDashboard";
        btnDashboard.Size = new Size(200, 52);
        btnDashboard.TabIndex = 2;
        btnDashboard.Tag = "perm:menu_dashboard";
        btnDashboard.Text = "    大屏看板";
        btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
        btnDashboard.UseVisualStyleBackColor = false;
        btnDashboard.Click += miDashboard_Click;
        btnDashboard.MouseEnter += navButton_MouseEnter;
        btnDashboard.MouseLeave += navButton_MouseLeave;
        // 
        // navTitle
        // 
        navTitle.Font = new Font("微软雅黑", 14F, FontStyle.Bold);
        navTitle.ForeColor = Color.LightSkyBlue;
        navTitle.Location = new Point(10, 100);
        navTitle.Name = "navTitle";
        navTitle.Size = new Size(200, 40);
        navTitle.TabIndex = 1;
        navTitle.Text = "工业上位机";
        navTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // navLogo
        // 
        navLogo.BackColor = Color.FromArgb(50, 100, 180);
        navLogo.Location = new Point(65, 35);
        navLogo.Name = "navLogo";
        navLogo.Size = new Size(90, 60);
        navLogo.TabIndex = 0;
        // 
        // contentPanel
        // 
        contentPanel.BackColor = Color.FromArgb(30, 35, 50);
        contentPanel.Controls.Add(lblPlcLed);
        contentPanel.Dock = DockStyle.Fill;
        contentPanel.Location = new Point(0, 0);
        contentPanel.Name = "contentPanel";
        contentPanel.Size = new Size(1793, 1020);
        contentPanel.TabIndex = 0;
        // 
        // lblPlcLed
        // 
        lblPlcLed.BackColor = Color.Red;
        lblPlcLed.BorderStyle = BorderStyle.FixedSingle;
        lblPlcLed.Location = new Point(1015, 10);
        lblPlcLed.Name = "lblPlcLed";
        lblPlcLed.Size = new Size(16, 16);
        lblPlcLed.TabIndex = 3;
        // 
        // tmrClock
        // 
        tmrClock.Interval = 1000;
        tmrClock.Tick += tmrClock_Tick;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(13F, 28F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(20, 30, 50);
        ClientSize = new Size(2027, 1095);
        Controls.Add(splitMain);
        Controls.Add(statusStrip1);
        Controls.Add(menuStrip1);
        MainMenuStrip = menuStrip1;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "MainForm";
        FormClosing += MainForm_FormClosing;
        Load += MainForm_Load;
        menuStrip1.ResumeLayout(false);
        menuStrip1.PerformLayout();
        statusStrip1.ResumeLayout(false);
        statusStrip1.PerformLayout();
        splitMain.Panel1.ResumeLayout(false);
        splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        splitMain.ResumeLayout(false);
        navPanel.ResumeLayout(false);
        contentPanel.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private System.Windows.Forms.MenuStrip menuStrip1;
    private System.Windows.Forms.ToolStripMenuItem miSystem;
    private System.Windows.Forms.ToolStripMenuItem miChangePwd;
    private System.Windows.Forms.ToolStripMenuItem miReconnectPlc;
    private System.Windows.Forms.ToolStripMenuItem miToggleMockData;
    private System.Windows.Forms.ToolStripSeparator tsmiSep1;
    private System.Windows.Forms.ToolStripMenuItem miLogout;
    private System.Windows.Forms.ToolStripMenuItem miExit;
    private System.Windows.Forms.ToolStripMenuItem miMonitor;
    private System.Windows.Forms.ToolStripMenuItem miDashboard;
    private System.Windows.Forms.ToolStripMenuItem miRealtime;
    private System.Windows.Forms.ToolStripMenuItem miHistory;
    private System.Windows.Forms.ToolStripMenuItem miData;
    private System.Windows.Forms.ToolStripMenuItem miRecipe;
    private System.Windows.Forms.ToolStripMenuItem miAlarm;
    private System.Windows.Forms.ToolStripMenuItem miManage;
    private System.Windows.Forms.ToolStripMenuItem miUser;
    private System.Windows.Forms.ToolStripMenuItem miSettings;
    private System.Windows.Forms.StatusStrip statusStrip1;
    private System.Windows.Forms.ToolStripStatusLabel tslUser;
    private System.Windows.Forms.ToolStripStatusLabel tslPlc;
    private System.Windows.Forms.ToolStripStatusLabel tslTime;
    private System.Windows.Forms.SplitContainer splitMain;
    private System.Windows.Forms.Panel navPanel;
    private System.Windows.Forms.Button btnDashboard;
    private System.Windows.Forms.Button btnRealtime;
    private System.Windows.Forms.Button btnHistory;
    private System.Windows.Forms.Button btnRecipe;
    private System.Windows.Forms.Button btnAlarm;
    private System.Windows.Forms.Button btnUser;
    private System.Windows.Forms.Button btnSettings;
    private System.Windows.Forms.Label navTitle;
    private System.Windows.Forms.Panel navLogo;
    private System.Windows.Forms.Panel contentPanel;
    private System.Windows.Forms.Panel lblPlcLed;
    private System.Windows.Forms.Timer tmrClock;
}