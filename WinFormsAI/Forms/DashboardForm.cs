using LiveChartsCore;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using ScottPlot.Colormaps;
using ScottPlot.Palettes;
using SkiaSharp;
using WinFormsAI.Common;
using WinFormsAI.DbContext;
using WinFormsAI.Entities;

namespace WinFormsAI.Forms;

/// <summary>
/// 大屏看板：无边框全屏，含设备状态灯、数字仪表、产量统计、LiveCharts 图表、滚动报警列表
/// </summary>
public partial class DashboardForm : Form
{
    private static readonly NLog.Logger _logger = NLog.LogManager.GetLogger("Operation");

    private int _tick = 0;
    private readonly List<double> _prodHistory = new();
    private readonly Random _rnd = new();
    
    private readonly List<AlarmDefinition> _alarmDefs = new();
    private int _lastAlarmTick = 0;

    public DashboardForm()
    {
        InitializeComponent();
        FormBorderStyle = FormBorderStyle.None;
        WindowState = FormWindowState.Maximized;
        DoubleBuffered = true;
    }

    private void DashboardForm_Load(object sender, EventArgs e)
    {
        // 退出按钮
        btnClose.Parent = this;
        btnClose.BringToFront();

        InitChart();
        LoadAlarms();

        tmrRefresh.Interval = AppConfig.DashboardRefreshMs;
        tmrRefresh.Start();
        tmrAlarm.Start();
        RefreshData();
    }

    /// <summary>初始化产量趋势图表（LiveCharts2）</summary>
    private void InitChart()
    {
        var series = new ColumnSeries<double>
        {
            Name = "产量",
            Values = new List<double>(),
            Fill = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(new SkiaSharp.SKColor(80, 200, 120)),
            Stroke = null,
            MaxBarWidth = 40
        };
        cartesianChart.Series = new ISeries[] { series };
        cartesianChart.XAxes = new[] { new Axis 
        { 
            Name = "时间点",
            Labels = new List<string>(), 
            LabelsRotation = 0, 
            TextSize = 24,
            LabelsPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SkiaSharp.SKColors.White),
            TicksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SkiaSharp.SKColors.LightGray),
            SubticksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SkiaSharp.SKColors.LightGray)
        } };
        cartesianChart.YAxes = new[] { new Axis 
        { 
            Name = "产量", 
            TextSize = 24, 
            MinLimit = 0,
            LabelsPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SkiaSharp.SKColors.White),
            TicksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SkiaSharp.SKColors.LightGray),
            SubticksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SkiaSharp.SKColors.LightGray)
        } };
        cartesianChart.LegendPosition = LegendPosition.Top;
        cartesianChart.LegendTextSize = 30;
        cartesianChart.LegendBackgroundPaint = new SolidColorPaint(new SKColor(80, 200, 120));
        cartesianChart.TooltipPosition = LiveChartsCore.Measure.TooltipPosition.Hidden;
    }

    /// <summary>刷新数据：读取 PLC/模拟，更新状态灯、数字、图表</summary>
    private void RefreshData()
    {
        _tick++;
        try
        {
            double temp = 0, press = 0; int speed = 0; int count = 0; bool motor = false, estop = false;

            if (Global.UseMockData)
            {
                temp = 50 + 20 * Math.Sin(_tick * 0.1) + _rnd.Next(-2, 3);
                press = 1.5 + 0.5 * Math.Sin(_tick * 0.07) + _rnd.NextDouble() * 0.1;
                speed = 1200 + (int)(100 * Math.Sin(_tick * 0.05));
                count = _tick * 7;
                motor = true;
                estop = false;
            }
            else if (Global.PlcService != null && Global.PlcService.IsConnected)
            {
                temp = Global.PlcService.ReadFloat("DB1.DBD0").Content;
                press = Global.PlcService.ReadFloat("DB1.DBD4").Content;
                speed = Global.PlcService.ReadInt16("DB1.DBW8").Content;
                count = Global.PlcService.ReadInt32("DB1.DBD10").Content;
                motor = Global.PlcService.ReadBool("M10.2").Content;
                estop = Global.PlcService.ReadBool("M10.3").Content;
            }

            // 更新时钟
            lblClock.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            // 更新数字仪表（数据有效性校验）
            if (temp < -100 || temp > 500) temp = 0;
            if (press < 0 || press > 100) press = 0;
            if (speed < 0 || speed > 10000) speed = 0;
            if (count < 0) count = 0;
            
            lblTemp.Text = temp.ToString("F1");
            lblPress.Text = press.ToString("F2");
            lblSpeed.Text = speed.ToString("F0");
            lblCount.Text = count.ToString("N0");

            // 产量进度
            int target = AppConfig.ProductionTarget;
            lblTarget.Text = target.ToString("N0");
            double rate = target > 0 ? count * 100.0 / target : 0;
            if (rate > 100) rate = 100;
            lblRate.Text = rate.ToString("F1") + "%";
            progressBar1.Value = (int)rate;

            // 状态灯
            SetLed(ledRun, true, Color.LimeGreen);
            SetLed(ledMotor, motor, motor ? Color.LimeGreen : Color.Red);
            SetLed(ledEstop, !estop, estop ? Color.Red : Color.LimeGreen);
            SetLed(ledPlc, Global.PlcService?.IsConnected ?? false, (Global.PlcService?.IsConnected ?? false) ? Color.LimeGreen : Color.Red);

            // 更新产量图表（保留最近 30 个点）
            _prodHistory.Add(count);
            if (_prodHistory.Count > 30) _prodHistory.RemoveAt(0);
            var col = cartesianChart.Series.FirstOrDefault() as ColumnSeries<double>;
            if (col != null) col.Values = _prodHistory.ToList();
            var xAxis = cartesianChart.XAxes.FirstOrDefault() as Axis;
            if (xAxis?.Labels is List<string> xLabels)
            {
                xLabels.Clear();
                for (int i = 0; i < _prodHistory.Count; i++) xLabels.Add((i + 1).ToString());
            }
        }
        catch (Exception ex)
        {
            _logger.Warn($"[看板] 刷新异常: {ex.Message}");
        }
    }

    /// <summary>设置状态灯颜色</summary>
    private void SetLed(Panel led, bool on, Color onColor)
    {
        if (led.InvokeRequired) { led.Invoke(new Action(() => SetLed(led, on, onColor))); return; }
        led.BackColor = on ? onColor : Color.Gray;
    }

    /// <summary>加载未确认报警到列表</summary>
    private void LoadAlarms()
    {
        try
        {
            using var db = SqlSugarContext.Instance.NewClient();
            var alarms = db.Queryable<AlarmRecord>()
                .Where(a => a.State == 0)
                .OrderByDescending(a => a.TriggerTime)
                .Take(50)
                .ToList();
            dgvAlarm.AutoGenerateColumns = false;
            dgvAlarm.DataSource = alarms;

            if (_alarmDefs.Count == 0)
            {
                _alarmDefs.AddRange(db.Queryable<AlarmDefinition>()
                    .Where(a => a.Status == 1)
                    .ToList());
            }
        }
        catch (Exception ex) { _logger.Warn($"[看板] 加载报警失败: {ex.Message}"); }
    }

    /// <summary>模拟触发报警</summary>
    private void SimulateAlarm()
    {
        if (_alarmDefs.Count == 0) return;
        
        int alarmInterval = 20;
        if (_tick - _lastAlarmTick < alarmInterval) return;

        if (_rnd.NextDouble() > 0.3) return;

        var def = _alarmDefs[_rnd.Next(_alarmDefs.Count)];
        
        try
        {
            using var db = SqlSugarContext.Instance.NewClient();
            
            bool exists = db.Queryable<AlarmRecord>()
                .Any(a => a.AlarmCode == def.AlarmCode && a.State == 0);
            if (exists) return;

            var record = new AlarmRecord
            {
                AlarmCode = def.AlarmCode,
                AlarmDesc = def.AlarmDesc,
                CurrentValue = (50 + _rnd.Next(30)).ToString("F1"),
                Level = def.Level,
                TriggerTime = DateTime.Now,
                State = 0
            };
            db.Insertable(record).ExecuteCommand();
            _logger.Info($"[看板] 模拟报警触发: {def.AlarmCode}");
            _lastAlarmTick = _tick;
        }
        catch (Exception ex) { _logger.Warn($"[看板] 模拟报警失败: {ex.Message}"); }
    }

    private void tmrRefresh_Tick(object sender, EventArgs e) => RefreshData();

    private void tmrAlarm_Tick(object sender, EventArgs e)
    {
        // 每 5 秒刷新报警列表，并滚动到最新
        if (_tick % 5 == 0) LoadAlarms();
        
        // 模拟报警触发（仅在 PLC 未连接时）
        if (Global.PlcService == null || !Global.PlcService.IsConnected)
        {
            SimulateAlarm();
        }
        
        if (dgvAlarm.Rows.Count > 0)
        {
            try { dgvAlarm.FirstDisplayedScrollingRowIndex = (dgvAlarm.FirstDisplayedScrollingRowIndex + 1) % dgvAlarm.Rows.Count; }
            catch { }
        }
    }

    private void btnClose_Click(object sender, EventArgs e)
    {
        if (tmrRefresh.Enabled)
        {
            tmrRefresh.Stop();
            tmrAlarm.Stop();
            btnClose.Text = "继续";
            btnClose.BackColor = Color.FromArgb(50, 150, 100);
        }
        else
        {
            tmrRefresh.Start();
            tmrAlarm.Start();
            btnClose.Text = "暂停";
            btnClose.BackColor = Color.FromArgb(200, 150, 50);
        }
    }

    private void DashboardForm_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape) btnClose_Click(sender, e);
    }
}
