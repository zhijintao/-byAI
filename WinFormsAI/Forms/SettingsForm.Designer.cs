namespace WinFormsAI.Forms;

partial class SettingsForm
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
        this.components = new System.ComponentModel.Container();
        this.tabMain = new System.Windows.Forms.TabControl();
        this.tabPlc = new System.Windows.Forms.TabPage();
        this.grpPlc = new System.Windows.Forms.GroupBox();
        this.lblIp = new System.Windows.Forms.Label();
        this.txtPlcIp = new System.Windows.Forms.TextBox();
        this.lblPort = new System.Windows.Forms.Label();
        this.numPort = new System.Windows.Forms.NumericUpDown();
        this.lblRack = new System.Windows.Forms.Label();
        this.numRack = new System.Windows.Forms.NumericUpDown();
        this.lblSlot = new System.Windows.Forms.Label();
        this.numSlot = new System.Windows.Forms.NumericUpDown();
        this.lblTimeout = new System.Windows.Forms.Label();
        this.numTimeout = new System.Windows.Forms.NumericUpDown();
        this.lblHeartbeat = new System.Windows.Forms.Label();
        this.numHeartbeat = new System.Windows.Forms.NumericUpDown();
        this.lblHeartAddr = new System.Windows.Forms.Label();
        this.txtHeartAddr = new System.Windows.Forms.TextBox();
        this.lblRetry = new System.Windows.Forms.Label();
        this.numRetry = new System.Windows.Forms.NumericUpDown();
        this.chkAutoReconnect = new System.Windows.Forms.CheckBox();
        this.tabDb = new System.Windows.Forms.TabPage();
        this.grpDb = new System.Windows.Forms.GroupBox();
        this.lblConn = new System.Windows.Forms.Label();
        this.txtDbConn = new System.Windows.Forms.TextBox();
        this.btnTogglePwd = new System.Windows.Forms.Button();
        this.btnEncrypt = new System.Windows.Forms.Button();
        this.btnTestDb = new System.Windows.Forms.Button();
        this.lblDbTip = new System.Windows.Forms.Label();
        this.tabDash = new System.Windows.Forms.TabPage();
        this.grpDash = new System.Windows.Forms.GroupBox();
        this.lblDashMs = new System.Windows.Forms.Label();
        this.numDashMs = new System.Windows.Forms.NumericUpDown();
        this.lblTarget = new System.Windows.Forms.Label();
        this.numTarget = new System.Windows.Forms.NumericUpDown();
        this.panelBtns = new System.Windows.Forms.Panel();
        this.btnSave = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        this.tabMain.SuspendLayout();
        this.tabPlc.SuspendLayout();
        this.grpPlc.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numPort)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numRack)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numSlot)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numTimeout)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numHeartbeat)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numRetry)).BeginInit();
        this.tabDb.SuspendLayout();
        this.grpDb.SuspendLayout();
        this.tabDash.SuspendLayout();
        this.grpDash.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numDashMs)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numTarget)).BeginInit();
        this.panelBtns.SuspendLayout();
        this.SuspendLayout();
        // tabMain
        this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tabMain.TabPages.Add(this.tabPlc);
        this.tabMain.TabPages.Add(this.tabDb);
        this.tabMain.TabPages.Add(this.tabDash);
        this.tabMain.BackColor = Color.FromArgb(30, 35, 50);
        this.tabMain.ForeColor = Color.LightSkyBlue;
        this.tabMain.Font = new Font("微软雅黑", 10F);
        // PLC Tab
        this.tabPlc.Text = "PLC 设置";
        this.tabPlc.BackColor = Color.FromArgb(35, 40, 60);
        this.grpPlc.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpPlc.Text = "西门子 S7-1200 连接参数";
        this.grpPlc.Padding = new System.Windows.Forms.Padding(20);
        this.grpPlc.ForeColor = Color.LightSkyBlue;
        this.grpPlc.Font = new Font("微软雅黑", 11F, FontStyle.Bold);
        this.grpPlc.BackColor = Color.FromArgb(35, 40, 60);
        // lblIp
        this.lblIp.Text = "IP 地址:";
        this.lblIp.Left = 30;
        this.lblIp.Top = 40;
        this.lblIp.AutoSize = true;
        this.lblIp.ForeColor = Color.LightGray;
        this.lblIp.Font = new Font("微软雅黑", 10.5F);
        this.grpPlc.Controls.Add(this.lblIp);
        // txtPlcIp
        this.txtPlcIp.Left = 120;
        this.txtPlcIp.Top = 37;
        this.txtPlcIp.Width = 220;
        this.txtPlcIp.Height = 34;
        this.txtPlcIp.Font = new Font("微软雅黑", 10.5F);
        this.txtPlcIp.ForeColor = Color.White;
        this.txtPlcIp.BackColor = Color.FromArgb(45, 50, 70);
        this.txtPlcIp.BorderStyle = BorderStyle.FixedSingle;
        this.grpPlc.Controls.Add(this.txtPlcIp);
        // lblPort
        this.lblPort.Text = "端口:";
        this.lblPort.Left = 30;
        this.lblPort.Top = 85;
        this.lblPort.AutoSize = true;
        this.lblPort.ForeColor = Color.LightGray;
        this.lblPort.Font = new Font("微软雅黑", 10.5F);
        this.grpPlc.Controls.Add(this.lblPort);
        // numPort
        this.numPort.Left = 120;
        this.numPort.Top = 82;
        this.numPort.Width = 110;
        this.numPort.Height = 34;
        this.numPort.Minimum = 1;
        this.numPort.Maximum = 65535;
        this.numPort.Value = 102;
        this.numPort.Font = new Font("微软雅黑", 10.5F);
        this.numPort.ForeColor = Color.White;
        this.numPort.BackColor = Color.FromArgb(45, 50, 70);
        this.grpPlc.Controls.Add(this.numPort);
        // lblRack
        this.lblRack.Text = "机架号:";
        this.lblRack.Left = 30;
        this.lblRack.Top = 130;
        this.lblRack.AutoSize = true;
        this.lblRack.ForeColor = Color.LightGray;
        this.lblRack.Font = new Font("微软雅黑", 10.5F);
        this.grpPlc.Controls.Add(this.lblRack);
        // numRack
        this.numRack.Left = 120;
        this.numRack.Top = 127;
        this.numRack.Width = 110;
        this.numRack.Height = 34;
        this.numRack.Minimum = 0;
        this.numRack.Maximum = 7;
        this.numRack.Value = 0;
        this.numRack.Font = new Font("微软雅黑", 10.5F);
        this.numRack.ForeColor = Color.White;
        this.numRack.BackColor = Color.FromArgb(45, 50, 70);
        this.grpPlc.Controls.Add(this.numRack);
        // lblSlot
        this.lblSlot.Text = "槽号:";
        this.lblSlot.Left = 30;
        this.lblSlot.Top = 175;
        this.lblSlot.AutoSize = true;
        this.lblSlot.ForeColor = Color.LightGray;
        this.lblSlot.Font = new Font("微软雅黑", 10.5F);
        this.grpPlc.Controls.Add(this.lblSlot);
        // numSlot
        this.numSlot.Left = 120;
        this.numSlot.Top = 172;
        this.numSlot.Width = 110;
        this.numSlot.Height = 34;
        this.numSlot.Minimum = 0;
        this.numSlot.Maximum = 31;
        this.numSlot.Value = 1;
        this.numSlot.Font = new Font("微软雅黑", 10.5F);
        this.numSlot.ForeColor = Color.White;
        this.numSlot.BackColor = Color.FromArgb(45, 50, 70);
        this.grpPlc.Controls.Add(this.numSlot);
        // lblTimeout
        this.lblTimeout.Text = "超时(ms):";
        this.lblTimeout.Left = 30;
        this.lblTimeout.Top = 220;
        this.lblTimeout.AutoSize = true;
        this.lblTimeout.ForeColor = Color.LightGray;
        this.lblTimeout.Font = new Font("微软雅黑", 10.5F);
        this.grpPlc.Controls.Add(this.lblTimeout);
        // numTimeout
        this.numTimeout.Left = 130;
        this.numTimeout.Top = 217;
        this.numTimeout.Width = 130;
        this.numTimeout.Height = 34;
        this.numTimeout.Minimum = 100;
        this.numTimeout.Maximum = 60000;
        this.numTimeout.Value = 3000;
        this.numTimeout.Font = new Font("微软雅黑", 10.5F);
        this.numTimeout.ForeColor = Color.White;
        this.numTimeout.BackColor = Color.FromArgb(45, 50, 70);
        this.grpPlc.Controls.Add(this.numTimeout);
        // lblHeartbeat
        this.lblHeartbeat.Text = "心跳周期(ms):";
        this.lblHeartbeat.Left = 30;
        this.lblHeartbeat.Top = 265;
        this.lblHeartbeat.AutoSize = true;
        this.lblHeartbeat.ForeColor = Color.LightGray;
        this.lblHeartbeat.Font = new Font("微软雅黑", 10.5F);
        this.grpPlc.Controls.Add(this.lblHeartbeat);
        // numHeartbeat
        this.numHeartbeat.Left = 145;
        this.numHeartbeat.Top = 262;
        this.numHeartbeat.Width = 130;
        this.numHeartbeat.Height = 34;
        this.numHeartbeat.Minimum = 1000;
        this.numHeartbeat.Maximum = 60000;
        this.numHeartbeat.Value = 5000;
        this.numHeartbeat.Font = new Font("微软雅黑", 10.5F);
        this.numHeartbeat.ForeColor = Color.White;
        this.numHeartbeat.BackColor = Color.FromArgb(45, 50, 70);
        this.grpPlc.Controls.Add(this.numHeartbeat);
        // lblHeartAddr
        this.lblHeartAddr.Text = "心跳地址:";
        this.lblHeartAddr.Left = 30;
        this.lblHeartAddr.Top = 310;
        this.lblHeartAddr.AutoSize = true;
        this.lblHeartAddr.ForeColor = Color.LightGray;
        this.lblHeartAddr.Font = new Font("微软雅黑", 10.5F);
        this.grpPlc.Controls.Add(this.lblHeartAddr);
        // txtHeartAddr
        this.txtHeartAddr.Left = 120;
        this.txtHeartAddr.Top = 307;
        this.txtHeartAddr.Width = 150;
        this.txtHeartAddr.Height = 34;
        this.txtHeartAddr.Font = new Font("微软雅黑", 10.5F);
        this.txtHeartAddr.ForeColor = Color.White;
        this.txtHeartAddr.BackColor = Color.FromArgb(45, 50, 70);
        this.txtHeartAddr.BorderStyle = BorderStyle.FixedSingle;
        this.grpPlc.Controls.Add(this.txtHeartAddr);
        // lblRetry
        this.lblRetry.Text = "重试次数:";
        this.lblRetry.Left = 30;
        this.lblRetry.Top = 355;
        this.lblRetry.AutoSize = true;
        this.lblRetry.ForeColor = Color.LightGray;
        this.lblRetry.Font = new Font("微软雅黑", 10.5F);
        this.grpPlc.Controls.Add(this.lblRetry);
        // numRetry
        this.numRetry.Left = 120;
        this.numRetry.Top = 352;
        this.numRetry.Width = 110;
        this.numRetry.Height = 34;
        this.numRetry.Minimum = 0;
        this.numRetry.Maximum = 10;
        this.numRetry.Value = 3;
        this.numRetry.Font = new Font("微软雅黑", 10.5F);
        this.numRetry.ForeColor = Color.White;
        this.numRetry.BackColor = Color.FromArgb(45, 50, 70);
        this.grpPlc.Controls.Add(this.numRetry);
        // chkAutoReconnect
        this.chkAutoReconnect.Text = "自动重连";
        this.chkAutoReconnect.Left = 30;
        this.chkAutoReconnect.Top = 400;
        this.chkAutoReconnect.AutoSize = true;
        this.chkAutoReconnect.ForeColor = Color.LightGray;
        this.chkAutoReconnect.Font = new Font("微软雅黑", 10.5F);
        this.chkAutoReconnect.BackColor = Color.Transparent;
        this.grpPlc.Controls.Add(this.chkAutoReconnect);
        this.tabPlc.Controls.Add(this.grpPlc);
        // 数据库 Tab
        this.tabDb.Text = "数据库设置";
        this.tabDb.BackColor = Color.FromArgb(35, 40, 60);
        this.grpDb.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpDb.Text = "MySQL 连接字符串（加密保存）";
        this.grpDb.Padding = new System.Windows.Forms.Padding(20);
        this.grpDb.ForeColor = Color.LightSkyBlue;
        this.grpDb.Font = new Font("微软雅黑", 11F, FontStyle.Bold);
        this.grpDb.BackColor = Color.FromArgb(35, 40, 60);
        // lblConn
        this.lblConn.Text = "连接字符串:";
        this.lblConn.Left = 30;
        this.lblConn.Top = 50;
        this.lblConn.AutoSize = true;
        this.lblConn.ForeColor = Color.LightGray;
        this.lblConn.Font = new Font("微软雅黑", 10.5F);
        this.grpDb.Controls.Add(this.lblConn);
        // txtDbConn
        this.txtDbConn.Left = 30;
        this.txtDbConn.Top = 82;
        this.txtDbConn.Width = 550;
        this.txtDbConn.Height = 75;
        this.txtDbConn.Multiline = true;
        this.txtDbConn.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtDbConn.UseSystemPasswordChar = true;
        this.txtDbConn.Font = new Font("微软雅黑", 9.5F);
        this.txtDbConn.ForeColor = Color.White;
        this.txtDbConn.BackColor = Color.FromArgb(45, 50, 70);
        this.txtDbConn.BorderStyle = BorderStyle.FixedSingle;
        this.grpDb.Controls.Add(this.txtDbConn);
        // btnTogglePwd
        this.btnTogglePwd.Text = "隐藏";
        this.btnTogglePwd.Left = 590;
        this.btnTogglePwd.Top = 82;
        this.btnTogglePwd.Width = 85;
        this.btnTogglePwd.Height = 32;
        this.btnTogglePwd.Font = new Font("微软雅黑", 9.5F);
        this.btnTogglePwd.ForeColor = Color.White;
        this.btnTogglePwd.BackColor = Color.FromArgb(50, 60, 90);
        this.btnTogglePwd.FlatStyle = FlatStyle.Flat;
        this.btnTogglePwd.Click += new System.EventHandler(this.btnTogglePwd_Click);
        this.grpDb.Controls.Add(this.btnTogglePwd);
        // btnEncrypt
        this.btnEncrypt.Text = "加密";
        this.btnEncrypt.Left = 590;
        this.btnEncrypt.Top = 122;
        this.btnEncrypt.Width = 85;
        this.btnEncrypt.Height = 32;
        this.btnEncrypt.Font = new Font("微软雅黑", 9.5F);
        this.btnEncrypt.ForeColor = Color.White;
        this.btnEncrypt.BackColor = Color.FromArgb(50, 60, 90);
        this.btnEncrypt.FlatStyle = FlatStyle.Flat;
        this.btnEncrypt.Click += new System.EventHandler(this.btnEncrypt_Click);
        this.grpDb.Controls.Add(this.btnEncrypt);
        // btnTestDb
        this.btnTestDb.Text = "测试连接";
        this.btnTestDb.Left = 30;
        this.btnTestDb.Top = 172;
        this.btnTestDb.Width = 130;
        this.btnTestDb.Height = 34;
        this.btnTestDb.Font = new Font("微软雅黑", 10.5F);
        this.btnTestDb.ForeColor = Color.White;
        this.btnTestDb.BackColor = Color.FromArgb(50, 150, 100);
        this.btnTestDb.FlatStyle = FlatStyle.Flat;
        this.btnTestDb.Click += new System.EventHandler(this.btnTestDb_Click);
        this.grpDb.Controls.Add(this.btnTestDb);
        // lblDbTip
        this.lblDbTip.Text = "示例：server=127.0.0.1;port=3306;user=root;password=123456;database=winforms_ai\r\n保存时将使用 AES 加密后写入 appsettings.json";
        this.lblDbTip.Left = 30;
        this.lblDbTip.Top = 220;
        this.lblDbTip.AutoSize = true;
        this.lblDbTip.ForeColor = Color.DarkGray;
        this.lblDbTip.Font = new Font("微软雅黑", 9.5F);
        this.grpDb.Controls.Add(this.lblDbTip);
        this.tabDb.Controls.Add(this.grpDb);
        // 大屏 Tab
        this.tabDash.Text = "看板设置";
        this.tabDash.BackColor = Color.FromArgb(35, 40, 60);
        this.grpDash.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpDash.Text = "大屏看板参数";
        this.grpDash.Padding = new System.Windows.Forms.Padding(20);
        this.grpDash.ForeColor = Color.LightSkyBlue;
        this.grpDash.Font = new Font("微软雅黑", 11F, FontStyle.Bold);
        this.grpDash.BackColor = Color.FromArgb(35, 40, 60);
        // lblDashMs
        this.lblDashMs.Text = "刷新周期(ms):";
        this.lblDashMs.Left = 25;
        this.lblDashMs.Top = 45;
        this.lblDashMs.AutoSize = true;
        this.lblDashMs.ForeColor = Color.LightGray;
        this.lblDashMs.Font = new Font("微软雅黑", 10F);
        this.grpDash.Controls.Add(this.lblDashMs);
        // numDashMs
        this.numDashMs.Left = 140;
        this.numDashMs.Top = 42;
        this.numDashMs.Width = 120;
        this.numDashMs.Height = 32;
        this.numDashMs.Minimum = 500;
        this.numDashMs.Maximum = 30000;
        this.numDashMs.Value = 2000;
        this.numDashMs.Font = new Font("微软雅黑", 10F);
        this.numDashMs.ForeColor = Color.White;
        this.numDashMs.BackColor = Color.FromArgb(45, 50, 70);
        this.grpDash.Controls.Add(this.numDashMs);
        // lblTarget
        this.lblTarget.Text = "产量目标:";
        this.lblTarget.Left = 25;
        this.lblTarget.Top = 90;
        this.lblTarget.AutoSize = true;
        this.lblTarget.ForeColor = Color.LightGray;
        this.lblTarget.Font = new Font("微软雅黑", 10F);
        this.grpDash.Controls.Add(this.lblTarget);
        // numTarget
        this.numTarget.Left = 100;
        this.numTarget.Top = 87;
        this.numTarget.Width = 140;
        this.numTarget.Height = 32;
        this.numTarget.Minimum = 1;
        this.numTarget.Maximum = 1000000;
        this.numTarget.Value = 10000;
        this.numTarget.Font = new Font("微软雅黑", 10F);
        this.numTarget.ForeColor = Color.White;
        this.numTarget.BackColor = Color.FromArgb(45, 50, 70);
        this.grpDash.Controls.Add(this.numTarget);
        this.tabDash.Controls.Add(this.grpDash);
        // 底部按钮
        this.panelBtns.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.panelBtns.Height = 55;
        this.panelBtns.BackColor = Color.FromArgb(40, 45, 65);
        // btnSave
        this.btnSave.Text = "保存";
        this.btnSave.Location = new Point(520, 10);
        this.btnSave.Size = new Size(100, 35);
        this.btnSave.Font = new Font("微软雅黑", 10F);
        this.btnSave.ForeColor = Color.White;
        this.btnSave.BackColor = Color.FromArgb(50, 150, 100);
        this.btnSave.FlatStyle = FlatStyle.Flat;
        this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
        // btnCancel
        this.btnCancel.Text = "取消";
        this.btnCancel.Location = new Point(630, 10);
        this.btnCancel.Size = new Size(100, 35);
        this.btnCancel.Font = new Font("微软雅黑", 10F);
        this.btnCancel.ForeColor = Color.White;
        this.btnCancel.BackColor = Color.FromArgb(50, 60, 90);
        this.btnCancel.FlatStyle = FlatStyle.Flat;
        this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
        this.panelBtns.Controls.Add(this.btnSave);
        this.panelBtns.Controls.Add(this.btnCancel);
        // 主窗体
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(800, 480);
        this.Controls.Add(this.tabMain);
        this.Controls.Add(this.panelBtns);
        this.Name = "SettingsForm";
        this.Text = "系统设置";
        this.BackColor = Color.FromArgb(30, 35, 50);
        this.Load += new System.EventHandler(this.SettingsForm_Load);
        this.tabMain.ResumeLayout(false);
        this.tabPlc.ResumeLayout(false);
        this.grpPlc.ResumeLayout(false);
        this.grpPlc.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numPort)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numRack)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numSlot)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numTimeout)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numHeartbeat)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numRetry)).EndInit();
        this.tabDb.ResumeLayout(false);
        this.grpDb.ResumeLayout(false);
        this.grpDb.PerformLayout();
        this.tabDash.ResumeLayout(false);
        this.grpDash.ResumeLayout(false);
        this.grpDash.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numDashMs)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numTarget)).EndInit();
        this.panelBtns.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.TabControl tabMain;
    private System.Windows.Forms.TabPage tabPlc;
    private System.Windows.Forms.GroupBox grpPlc;
    private System.Windows.Forms.Label lblIp;
    private System.Windows.Forms.TextBox txtPlcIp;
    private System.Windows.Forms.Label lblPort;
    private System.Windows.Forms.NumericUpDown numPort;
    private System.Windows.Forms.Label lblRack;
    private System.Windows.Forms.NumericUpDown numRack;
    private System.Windows.Forms.Label lblSlot;
    private System.Windows.Forms.NumericUpDown numSlot;
    private System.Windows.Forms.Label lblTimeout;
    private System.Windows.Forms.NumericUpDown numTimeout;
    private System.Windows.Forms.Label lblHeartbeat;
    private System.Windows.Forms.NumericUpDown numHeartbeat;
    private System.Windows.Forms.Label lblHeartAddr;
    private System.Windows.Forms.TextBox txtHeartAddr;
    private System.Windows.Forms.Label lblRetry;
    private System.Windows.Forms.NumericUpDown numRetry;
    private System.Windows.Forms.CheckBox chkAutoReconnect;
    private System.Windows.Forms.TabPage tabDb;
    private System.Windows.Forms.GroupBox grpDb;
    private System.Windows.Forms.Label lblConn;
    private System.Windows.Forms.TextBox txtDbConn;
    private System.Windows.Forms.Button btnTogglePwd;
    private System.Windows.Forms.Button btnEncrypt;
    private System.Windows.Forms.Button btnTestDb;
    private System.Windows.Forms.Label lblDbTip;
    private System.Windows.Forms.TabPage tabDash;
    private System.Windows.Forms.GroupBox grpDash;
    private System.Windows.Forms.Label lblDashMs;
    private System.Windows.Forms.NumericUpDown numDashMs;
    private System.Windows.Forms.Label lblTarget;
    private System.Windows.Forms.NumericUpDown numTarget;
    private System.Windows.Forms.Panel panelBtns;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnCancel;
}