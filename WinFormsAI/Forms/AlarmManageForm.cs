using SqlSugar;
using WinFormsAI.Common;
using WinFormsAI.DbContext;
using WinFormsAI.Entities;

namespace WinFormsAI.Forms;

/// <summary>
/// 报警管理窗体：左侧为报警定义管理（增删改 + 启用/禁用）；
/// 右侧通过 Tab 切换“实时报警（未确认）”与“历史报警（含已恢复）”，
/// 支持单条/批量确认、时间段查询、按等级筛选、CSV 导出。
/// </summary>
public partial class AlarmManageForm : Form
{
    private static readonly NLog.Logger _logger = NLog.LogManager.GetLogger("Operation");

    public AlarmManageForm()
    {
        InitializeComponent();
        Text = "报警管理";
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        // 2. 将设计器看不懂的 Lambda 事件绑定写在这里！安全且完全不影响预览
        this.FormClosing += (s, e) => tmrRefresh.Stop();
    }

    private void AlarmManageForm_Load(object sender, EventArgs e)
    {
        // 权限：报警管理按钮
        btnAck.Tag = "perm:btn_alarm_manage";
        btnAckAll.Tag = "perm:btn_alarm_manage";
        btnDefAdd.Tag = "perm:btn_alarm_manage";
        btnDefDel.Tag = "perm:btn_alarm_manage";
        PermissionManager.ApplyToForm(this);

        cmbLevel.SelectedIndex = 0;
        cmbDefLevel.SelectedIndex = 0;
        cmbDefStatus.SelectedIndex = 1;

        dtpStart.Value = DateTime.Today.AddDays(-1);
        dtpEnd.Value = DateTime.Now;

        LoadDefinitions();
        LoadActiveAlarms();
        LoadHistoryAlarms(1);

        // 启动 3 秒一次的实时刷新定时器
        tmrRefresh.Interval = 3000;
        tmrRefresh.Tick += (s, e) => LoadActiveAlarms();
        tmrRefresh.Start();
    }

    #region 报警定义
    private void LoadDefinitions()
    {
        var list = SqlSugarContext.Instance.Db.Queryable<AlarmDefinition>()
            .OrderBy(d => d.Level).OrderBy(d => d.Id).ToList();
        dgvDef.AutoGenerateColumns = false;
        dgvDef.DataSource = list;
    }

    private void dgvDef_SelectionChanged(object sender, EventArgs e)
    {
        if (dgvDef.CurrentRow?.DataBoundItem is AlarmDefinition d)
        {
            txtDefCode.Text = d.AlarmCode;
            txtDefDesc.Text = d.AlarmDesc;
            txtDefTag.Text = d.TagCode;
            txtDefAddr.Text = d.Address;
            cmbDefLevel.SelectedIndex = Math.Min(d.Level - 1, cmbDefLevel.Items.Count - 1);
            cmbDefStatus.SelectedIndex = d.Status;
        }
    }

    private void btnDefAdd_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtDefCode.Text)) { MessageBox.Show("请输入报警编码"); return; }
        var db = SqlSugarContext.Instance.Db;
        if (db.Queryable<AlarmDefinition>().Any(d => d.AlarmCode == txtDefCode.Text.Trim()))
        { MessageBox.Show("报警编码已存在"); return; }
        var d = new AlarmDefinition
        {
            AlarmCode = txtDefCode.Text.Trim(),
            AlarmDesc = txtDefDesc.Text.Trim(),
            TagCode = txtDefTag.Text.Trim(),
            Address = txtDefAddr.Text.Trim(),
            Level = cmbDefLevel.SelectedIndex + 1,
            Status = cmbDefStatus.SelectedIndex
        };
        db.Insertable(d).ExecuteCommand();
        _logger.Info($"[报警] 新增报警定义 {d.AlarmCode}");
        LoadDefinitions();
    }

    private void btnDefUpdate_Click(object sender, EventArgs e)
    {
        if (dgvDef.CurrentRow?.DataBoundItem is not AlarmDefinition d) { MessageBox.Show("请选择报警定义"); return; }
        d.AlarmDesc = txtDefDesc.Text.Trim();
        d.TagCode = txtDefTag.Text.Trim();
        d.Address = txtDefAddr.Text.Trim();
        d.Level = cmbDefLevel.SelectedIndex + 1;
        d.Status = cmbDefStatus.SelectedIndex;
        SqlSugarContext.Instance.Db.Updateable(d).ExecuteCommand();
        _logger.Info($"[报警] 修改报警定义 id={d.Id}");
        LoadDefinitions();
    }

    private void btnDefDel_Click(object sender, EventArgs e)
    {
        if (dgvDef.CurrentRow?.DataBoundItem is not AlarmDefinition d) return;
        if (MessageBox.Show($"确定删除报警定义 {d.AlarmCode}？", "确认", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        SqlSugarContext.Instance.Db.Deleteable<AlarmDefinition>().Where(x => x.Id == d.Id).ExecuteCommand();
        _logger.Info($"[报警] 删除报警定义 id={d.Id}");
        LoadDefinitions();
    }
    #endregion

    #region 实时报警
    private void LoadActiveAlarms()
    {
        if (IsDisposed || !IsHandleCreated) return;
        var list = SqlSugarContext.Instance.Db.Queryable<AlarmRecord>()
            .Where(r => r.State == 0)
            .OrderBy(r => r.TriggerTime, OrderByType.Desc)
            .ToList();
        if (dgvActive.InvokeRequired)
        {
            dgvActive.Invoke(new Action(() =>
            {
                dgvActive.AutoGenerateColumns = false;
                dgvActive.DataSource = list;
                lblActiveCount.Text = $"未确认报警：{list.Count} 条";
            }));
        }
        else
        {
            dgvActive.AutoGenerateColumns = false;
            dgvActive.DataSource = list;
            lblActiveCount.Text = $"未确认报警：{list.Count} 条";
        }
    }

    private void btnAck_Click(object sender, EventArgs e)
    {
        if (dgvActive.CurrentRow?.DataBoundItem is not AlarmRecord r) { MessageBox.Show("请选择报警记录"); return; }
        AckRecords(new List<int> { r.Id });
    }

    private void btnAckAll_Click(object sender, EventArgs e)
    {
        var ids = dgvActive.Rows.Cast<DataGridViewRow>()
            .Where(row => row.DataBoundItem is AlarmRecord)
            .Select(row => ((AlarmRecord)row.DataBoundItem).Id).ToList();
        if (ids.Count == 0) { MessageBox.Show("没有未确认的报警"); return; }
        AckRecords(ids);
    }

    private void AckRecords(List<int> ids)
    {
        if (ids.Count == 0) return;
        var db = SqlSugarContext.Instance.Db;
        string op = Global.CurrentUser?.UserName ?? "system";
        db.Updateable<AlarmRecord>()
            .SetColumns(r => new AlarmRecord { State = 1, AckTime = DateTime.Now, AckBy = op })
            .Where(r => ids.Contains(r.Id))
            .ExecuteCommand();
        _logger.Info($"[报警] 确认报警 ids=[{string.Join(",", ids)}]");
        LoadActiveAlarms();
    }
    #endregion

    #region 历史报警
    private int _pageIndex = 1;
    private int _totalCount = 0;
    private const int _pageSize = 50;

    private void LoadHistoryAlarms(int page)
    {
        _pageIndex = page;
        var db = SqlSugarContext.Instance.Db;
        var exp = Expressionable.Create<AlarmRecord>()
            .And(r => r.TriggerTime >= dtpStart.Value)
            .And(r => r.TriggerTime <= dtpEnd.Value);

        int lv = cmbLevel.SelectedIndex;
        if (lv > 0) exp = exp.And(r => r.Level == lv);

        int total = 0;
        var list = db.Queryable<AlarmRecord>()
            .Where(exp.ToExpression())
            .OrderBy(r => r.TriggerTime, OrderByType.Desc)
            .ToPageList(_pageIndex, _pageSize, ref total);
        _totalCount = total;
        dgvHist.AutoGenerateColumns = false;
        dgvHist.DataSource = list;
        lblPage.Text = $"第 {_pageIndex} 页 / 共 {(_totalCount + _pageSize - 1) / _pageSize} 页（总 {_totalCount} 条）";
    }

    private void btnQuery_Click(object sender, EventArgs e) => LoadHistoryAlarms(1);
    private void btnFirst_Click(object sender, EventArgs e) => LoadHistoryAlarms(1);
    private void btnPrev_Click(object sender, EventArgs e) => LoadHistoryAlarms(Math.Max(1, _pageIndex - 1));
    private void btnNext_Click(object sender, EventArgs e)
    {
        int maxPage = (_totalCount + _pageSize - 1) / _pageSize;
        LoadHistoryAlarms(Math.Min(maxPage, _pageIndex + 1));
    }
    private void btnLast_Click(object sender, EventArgs e)
    {
        int maxPage = (_totalCount + _pageSize - 1) / _pageSize;
        LoadHistoryAlarms(Math.Max(1, maxPage));
    }

    private void btnExport_Click(object sender, EventArgs e)
    {
        using var dlg = new SaveFileDialog { Filter = "CSV 文件|*.csv", FileName = $"历史报警_{DateTime.Now:yyyyMMddHHmmss}.csv" };
        if (dlg.ShowDialog() != DialogResult.OK) return;
        var db = SqlSugarContext.Instance.Db;
        var exp = Expressionable.Create<AlarmRecord>()
            .And(r => r.TriggerTime >= dtpStart.Value)
            .And(r => r.TriggerTime <= dtpEnd.Value);
        int lv = cmbLevel.SelectedIndex;
        if (lv > 0) exp = exp.And(r => r.Level == lv);
        var list = db.Queryable<AlarmRecord>().Where(exp.ToExpression())
            .OrderBy(r => r.TriggerTime, OrderByType.Desc).ToList();
        using var sw = new System.IO.StreamWriter(dlg.FileName, false, System.Text.Encoding.UTF8);
        sw.WriteLine("ID,报警编码,描述,等级,触发时间,确认时间,确认人,恢复时间,状态");
        foreach (var r in list)
        {
            string state = r.State == 0 ? "未确认" : r.State == 1 ? "已确认" : "已恢复";
            sw.WriteLine($"{r.Id},{r.AlarmCode},{r.AlarmDesc},{r.Level},{r.TriggerTime:yyyy-MM-dd HH:mm:ss}," +
                         $"{r.AckTime?.ToString("yyyy-MM-dd HH:mm:ss")},{r.AckBy},{r.RecoverTime?.ToString("yyyy-MM-dd HH:mm:ss")},{state}");
        }
        _logger.Info($"[报警] 导出历史报警 {list.Count} 条 → {dlg.FileName}");
        MessageBox.Show($"导出成功，共 {list.Count} 条", "提示");
    }
    #endregion
}
