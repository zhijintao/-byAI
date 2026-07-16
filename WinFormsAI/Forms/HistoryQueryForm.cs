using SqlSugar;
using WinFormsAI.DbContext;
using WinFormsAI.Entities;

namespace WinFormsAI.Forms;

/// <summary>
/// 历史数据查询窗体：按时间段 + 点位分页查询 DataGridView
/// </summary>
public partial class HistoryQueryForm : Form
{
    private static readonly NLog.Logger _logger = NLog.LogManager.GetLogger("Operation");

    private int _pageIndex = 1;
    private int _pageSize = 50;
    private int _totalCount = 0;

    public HistoryQueryForm()
    {
        InitializeComponent();
        Text = "历史数据查询";
        WindowState = FormWindowState.Maximized;
    }

    private void HistoryQueryForm_Load(object sender, EventArgs e)
    {
        dtpStart.Value = DateTime.Today.AddDays(-1);
        dtpEnd.Value = DateTime.Now;
        LoadTags();
        cmbPageSize.SelectedIndex = 0;
        BindGrid();
    }

    private void LoadTags()
    {
        try
        {
            var db = SqlSugarContext.Instance.Db;
            var tags = db.Queryable<RealtimeData>()
                .Select(t => new { t.TagCode, t.TagName })
                .Distinct()
                .ToList();
            cmbTag.Items.Clear();
            cmbTag.Items.Add("全部点位");
            foreach (var t in tags)
                cmbTag.Items.Add(t.TagCode);
            cmbTag.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "[历史] 加载点位失败");
        }
    }

    private void btnQuery_Click(object sender, EventArgs e)
    {
        _pageIndex = 1;
        BindGrid();
    }

    /// <summary>按条件分页查询</summary>
    private void BindGrid()
    {
        try
        {
            var db = SqlSugarContext.Instance.Db;
            DateTime start = dtpStart.Value;
            DateTime end = dtpEnd.Value;
            string tag = cmbTag.SelectedIndex == 0 ? null : cmbTag.SelectedItem.ToString();

            var exp = Expressionable.Create<HistoryData>()
                .And(h => h.RecordTime >= start && h.RecordTime <= end);

            if (!string.IsNullOrEmpty(tag))
                exp = exp.And(h => h.TagCode == tag);

            int total = _totalCount;
            var list = db.Queryable<HistoryData>()
                .Where(exp.ToExpression())
                .OrderBy(h => h.RecordTime, OrderByType.Desc)
                .ToPageList(_pageIndex, _pageSize, ref total);
            _totalCount = total;

            dgvHistory.AutoGenerateColumns = false;
            dgvHistory.DataSource = list;

            lblPage.Text = $"第 {_pageIndex} / {GetPageCount()} 页    共 {_totalCount} 条";
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "[历史] 查询失败");
            MessageBox.Show("查询失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private int GetPageCount()
    {
        if (_totalCount <= 0) return 1;
        return (int)Math.Ceiling(_totalCount * 1.0 / _pageSize);
    }

    private void btnFirst_Click(object sender, EventArgs e) { _pageIndex = 1; BindGrid(); }
    private void btnPrev_Click(object sender, EventArgs e) { if (_pageIndex > 1) { _pageIndex--; BindGrid(); } }
    private void btnNext_Click(object sender, EventArgs e) { if (_pageIndex < GetPageCount()) { _pageIndex++; BindGrid(); } }
    private void btnLast_Click(object sender, EventArgs e) { _pageIndex = GetPageCount(); BindGrid(); }

    private void cmbPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cmbPageSize.SelectedItem == null) return;
        _pageSize = int.Parse(cmbPageSize.SelectedItem.ToString()!);
        _pageIndex = 1;
        BindGrid();
    }

    private void btnExport_Click(object sender, EventArgs e)
    {
        // 简单导出当前页到 CSV
        using var sfd = new SaveFileDialog { Filter = "CSV 文件|*.csv", FileName = $"历史数据_{DateTime.Now:yyyyMMddHHmmss}.csv" };
        if (sfd.ShowDialog() != DialogResult.OK) return;
        try
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("ID,点位编码,点位名称,数值,单位,采集时间");
            foreach (DataGridViewRow row in dgvHistory.Rows)
            {
                if (row.DataBoundItem is not HistoryData h) continue;
                sb.AppendLine($"{h.Id},{h.TagCode},{h.TagName},{h.Value},{h.Unit},{h.RecordTime:yyyy-MM-dd HH:mm:ss}");
            }
            File.WriteAllText(sfd.FileName, sb.ToString(), System.Text.Encoding.UTF8);
            MessageBox.Show("导出成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("导出失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
