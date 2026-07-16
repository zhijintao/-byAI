using System.Text.Json.Nodes;
using WinFormsAI.Common;
using WinFormsAI.DbContext;

namespace WinFormsAI.Forms;

/// <summary>
/// 系统设置窗体：维护 PLC IP/端口/机架/槽号、心跳地址、重试次数等；
/// 数据库连接字符串以 AES 加密形式保存到 appsettings.json（数据库连接仅显示掩码）。
/// 保存后自动重启 PLC 服务以便使用新配置。
/// </summary>
public partial class SettingsForm : Form
{
    private static readonly NLog.Logger _logger = NLog.LogManager.GetLogger("Operation");
    private bool _isEncrypted = true;

    public SettingsForm()
    {
        InitializeComponent();
        Text = "系统设置";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
    }

    private void SettingsForm_Load(object sender, EventArgs e)
    {
        // 权限：仅管理员可保存
        btnSave.Tag = "perm:menu_system_settings";
        btnTestDb.Tag = "perm:menu_system_settings";
        PermissionManager.ApplyToForm(this);

        // PLC
        txtPlcIp.Text = AppConfig.PlcIp;
        numPort.Value = AppConfig.PlcPort;
        numRack.Value = AppConfig.PlcRack;
        numSlot.Value = AppConfig.PlcSlot;
        numTimeout.Value = AppConfig.PlcTimeout;
        numHeartbeat.Value = AppConfig.PlcHeartbeatMs;
        numRetry.Value = AppConfig.PlcRetryCount;
        txtHeartAddr.Text = AppConfig.PlcHeartbeatAddress;
        chkAutoReconnect.Checked = AppConfig.PlcAutoReconnect;

        // 数据库连接字符串（默认加密显示，提供“显示/隐藏”切换）
        txtDbConn.UseSystemPasswordChar = true;
        txtDbConn.Text = AppConfig.DbConnectionString;
        _isEncrypted = false; // 直接显示明文，但用 UseSystemPasswordChar 遮掩

        // 大屏设置
        numDashMs.Value = AppConfig.DashboardRefreshMs;
        numTarget.Value = AppConfig.ProductionTarget;
    }

    private void btnTogglePwd_Click(object sender, EventArgs e)
    {
        txtDbConn.UseSystemPasswordChar = !txtDbConn.UseSystemPasswordChar;
        btnTogglePwd.Text = txtDbConn.UseSystemPasswordChar ? "显示" : "隐藏";
    }

    private void btnEncrypt_Click(object sender, EventArgs e)
    {
        // 将当前明文加密为 Base64（仅在确认需要时使用）
        if (_isEncrypted)
        {
            // 当前已加密，进行解密展示
            try
            {
                txtDbConn.Text = SecurityHelper.AesDecrypt(txtDbConn.Text, AppConfig.EncryptKey);
                _isEncrypted = false;
                btnEncrypt.Text = "加密";
            }
            catch
            {
                MessageBox.Show("解密失败：内容不是有效的加密串");
            }
        }
        else
        {
            txtDbConn.Text = SecurityHelper.AesEncrypt(txtDbConn.Text, AppConfig.EncryptKey);
            _isEncrypted = true;
            btnEncrypt.Text = "解密";
            MessageBox.Show("已加密为 Base64 文本，保存时将写入加密后的字符串。");
        }
    }

    private void btnTestDb_Click(object sender, EventArgs e)
    {
        string conn = txtDbConn.Text.Trim();
        // 如果当前显示的是加密串，先解密
        if (_isEncrypted) conn = SecurityHelper.AesDecrypt(conn, AppConfig.EncryptKey);
        try
        {
            using var tmp = new SqlSugar.SqlSugarClient(new SqlSugar.ConnectionConfig
            {
                ConnectionString = conn,
                DbType = SqlSugar.DbType.MySql,
                IsAutoCloseConnection = true
            });
            tmp.Open();
            tmp.Ado.ExecuteCommand("SELECT 1");
            _logger.Info("[系统设置] 测试数据库连接成功");
            MessageBox.Show("数据库连接成功", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "[系统设置] 测试数据库连接失败");
            MessageBox.Show($"连接失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtPlcIp.Text)) { MessageBox.Show("请输入 PLC IP"); return; }
        if (string.IsNullOrWhiteSpace(txtDbConn.Text)) { MessageBox.Show("请输入数据库连接字符串"); return; }

        // 数据库连接字符串：如果是明文，加密后保存
        string dbConn = txtDbConn.Text.Trim();
        if (!_isEncrypted)
        {
            dbConn = SecurityHelper.AesEncrypt(dbConn, AppConfig.EncryptKey);
        }

        var updates = new Dictionary<string, string>
        {
            ["Database:ConnectionString"] = dbConn,
            ["Plc:IpAddress"] = txtPlcIp.Text.Trim(),
            ["Plc:Port"] = numPort.Value.ToString(),
            ["Plc:Rack"] = numRack.Value.ToString(),
            ["Plc:Slot"] = numSlot.Value.ToString(),
            ["Plc:Timeout"] = numTimeout.Value.ToString(),
            ["Plc:HeartbeatIntervalMs"] = numHeartbeat.Value.ToString(),
            ["Plc:HeartbeatAddress"] = txtHeartAddr.Text.Trim(),
            ["Plc:RetryCount"] = numRetry.Value.ToString(),
            ["Plc:AutoReconnect"] = chkAutoReconnect.Checked.ToString().ToLower(),
            ["Dashboard:RefreshIntervalMs"] = numDashMs.Value.ToString(),
            ["Dashboard:ProductionTarget"] = numTarget.Value.ToString()
        };
        try
        {
            AppConfig.Save(updates);
            _logger.Info("[系统设置] 保存系统设置成功");
            MessageBox.Show("保存成功，部分设置（如 PLC 连接）将在下次启动时或重启 PLC 后生效", "提示",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // 尝试重新初始化 PLC 连接
            if (Global.PlcService != null)
            {
                try { Global.PlcService.Disconnect(); } catch { }
                try { Global.PlcService.Connect(); } catch { }
            }
            // 重新初始化 SqlSugar 连接
            SqlSugarContext.Instance.Reload();
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "[系统设置] 保存系统设置失败");
            MessageBox.Show($"保存失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnCancel_Click(object sender, EventArgs e) => Close();
}
