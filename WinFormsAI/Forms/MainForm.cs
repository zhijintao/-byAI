using WinFormsAI.Common;
using WinFormsAI.Plc;

namespace WinFormsAI.Forms;

public partial class MainForm : Form
{
    private static readonly NLog.Logger _logger = NLog.LogManager.GetLogger("Operation");
    private Button _selectedNavButton;

    public MainForm()
    {
        InitializeComponent();
        Text = Global.AppTitle + " v1.0";
        WindowState = FormWindowState.Maximized;
        Global.MainFormInstance = this;
    }

    private void MainForm_Load(object sender, EventArgs e)
    {
        try
        {
            tslUser.Text = $"用户：{Global.CurrentUser?.UserName} ({Global.CurrentRoleName})";
            tslTime.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            PermissionManager.ApplyToForm(this);
            InitPlc();
            tmrClock.Start();
            SelectNavButton(btnDashboard);
            OpenChildForm<DashboardForm>("大屏看板");
            _logger.Info($"[系统] 用户 {Global.CurrentUser?.UserName} 进入主界面");
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "[系统] 主窗体加载异常");
            MessageBox.Show("主窗体加载异常: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void InitPlc()
    {
        try
        {
            Global.PlcService = new SiemensS7Service(
                AppConfig.PlcIp, AppConfig.PlcPort,
                AppConfig.PlcRack, AppConfig.PlcSlot,
                AppConfig.PlcTimeout)
            {
                HeartbeatAddress = AppConfig.PlcHeartbeatAddress,
                HeartbeatIntervalMs = AppConfig.PlcHeartbeatMs,
                RetryCount = AppConfig.PlcRetryCount,
                AutoReconnect = AppConfig.PlcAutoReconnect
            };

            Global.PlcService.ConnectionChanged += (s, connected) =>
            {
                this.BeginInvoke(new Action(() =>
                {
                    tslPlc.Text = connected ? "PLC：已连接" : "PLC：未连接";
                    tslPlc.BackColor = connected ? Color.FromArgb(80, 200, 100) : Color.FromArgb(220, 80, 80);
                    lblPlcLed.BackColor = connected ? Color.LimeGreen : Color.Red;
                }));
            };

            var r = Global.PlcService.Connect();
            if (!r.IsSuccess)
            {
                tslPlc.Text = "PLC：未连接";
                tslPlc.BackColor = Color.FromArgb(220, 80, 80);
            }
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "[PLC] 初始化异常");
        }
    }

    #region 菜单事件

    private void miDashboard_Click(object sender, EventArgs e)
    {
        SelectNavButton(btnDashboard);
        OpenChildForm<DashboardForm>("大屏看板");
    }

    private void miRealtime_Click(object sender, EventArgs e)
    {
        SelectNavButton(btnRealtime);
        OpenChildForm<RealtimeTrendForm>("实时趋势");
    }

    private void miHistory_Click(object sender, EventArgs e)
    {
        SelectNavButton(btnHistory);
        OpenChildForm<HistoryQueryForm>("历史查询");
    }

    private void miRecipe_Click(object sender, EventArgs e)
    {
        SelectNavButton(btnRecipe);
        OpenChildForm<RecipeForm>("配方管理");
    }

    private void miAlarm_Click(object sender, EventArgs e)
    {
        SelectNavButton(btnAlarm);
        OpenChildForm<AlarmManageForm>("报警管理");
    }

    private void miUser_Click(object sender, EventArgs e)
    {
        SelectNavButton(btnUser);
        OpenChildForm<UserManageForm>("用户管理");
    }

    private void miSettings_Click(object sender, EventArgs e)
    {
        SelectNavButton(btnSettings);
        OpenChildForm<SettingsForm>("系统设置");
    }

    private void miChangePwd_Click(object sender, EventArgs e)
    {
        using var f = new ChangePasswordForm();
        f.ShowDialog(this);
    }

    private void miReconnectPlc_Click(object sender, EventArgs e)
        {
            if (Global.PlcService == null) return;
            Task.Run(() =>
            {
                Global.PlcService.Disconnect();
                Global.PlcService.Connect();
            });
        }

        private void miToggleMockData_Click(object sender, EventArgs e)
        {
            if (Global.PlcService == null || !Global.PlcService.IsConnected)
            {
                MessageBox.Show("请先连接 PLC 后再启用模拟数据模式！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Global.UseMockData = !Global.UseMockData;
            miToggleMockData.Text = Global.UseMockData ? "关闭模拟数据" : "启用模拟数据";
            miToggleMockData.ForeColor = Global.UseMockData ? Color.LightGreen : Color.LightSkyBlue;
            MessageBox.Show(Global.UseMockData ? "已启用模拟数据模式" : "已关闭模拟数据模式", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

    private void miLogout_Click(object sender, EventArgs e)
    {
        if (MessageBox.Show("确定要注销当前用户吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            _logger.Info($"[系统] 用户 {Global.CurrentUser?.UserName} 注销");
            Global.PlcService?.Disconnect();
            Global.Clear();
            this.Hide();
            using var login = new LoginForm();
            if (login.ShowDialog() == DialogResult.OK)
            {
                PermissionManager.ApplyToForm(this);
                tslUser.Text = $"用户：{Global.CurrentUser?.UserName} ({Global.CurrentRoleName})";
                this.Show();
                Global.PlcService?.Connect();
            }
            else
            {
                Application.Exit();
            }
        }
    }

    private void miExit_Click(object sender, EventArgs e)
    {
        if (MessageBox.Show("确定退出系统吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            Application.Exit();
        }
    }

    #endregion

    private void SelectNavButton(Button btn)
    {
        if (_selectedNavButton != null)
        {
            _selectedNavButton.BackColor = Color.Transparent;
            _selectedNavButton.ForeColor = Color.LightGray;
            _selectedNavButton.FlatAppearance.BorderSize = 0;
            _selectedNavButton.FlatAppearance.BorderColor = Color.FromArgb(50, 100, 180);
        }
        _selectedNavButton = btn;
        if (btn != null)
        {
            btn.BackColor = Color.FromArgb(50, 100, 180);
            btn.ForeColor = Color.White;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Color.LightSkyBlue;
        }
    }

    private void navButton_MouseEnter(object sender, EventArgs e)
    {
        if (sender is Button btn && btn != _selectedNavButton)
        {
            btn.BackColor = Color.FromArgb(40, 60, 100);
        }
    }

    private void navButton_MouseLeave(object sender, EventArgs e)
    {
        if (sender is Button btn)
        {
            if (btn == _selectedNavButton)
            {
                btn.BackColor = Color.FromArgb(50, 100, 180);
            }
            else
            {
                btn.BackColor = Color.Transparent;
            }
        }
    }

    private void OpenChildForm<T>(string title) where T : Form, new()
    {
        foreach (var ctrl in contentPanel.Controls)
        {
            if (ctrl is T existing)
            {
                existing.BringToFront();
                if (existing.WindowState == FormWindowState.Minimized)
                    existing.WindowState = FormWindowState.Normal;
                return;
            }
        }

        var child = new T
        {
            TopLevel = false,
            FormBorderStyle = FormBorderStyle.None,
            Dock = DockStyle.Fill,
            Text = title
        };
        contentPanel.Controls.Add(child);
        child.Show();
        child.BringToFront();
    }

    private void tmrClock_Tick(object sender, EventArgs e)
    {
        tslTime.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
    }

    private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        try
        {
            _logger.Info("[系统] 系统退出");
            Global.PlcService?.Disconnect();
            Global.PlcService?.Dispose();
        }
        catch { }
    }
}