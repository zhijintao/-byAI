using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using SkiaSharp;
using WinFormsAI.Common;
using WinFormsAI.DbContext;

namespace WinFormsAI.Forms;

public partial class RealtimeTrendForm : Form
{
    private static readonly NLog.Logger _logger = NLog.LogManager.GetLogger("Operation");

    private const int POINTS = 120;

    private readonly double[] _temp = new double[POINTS];
    private readonly double[] _press = new double[POINTS];
    private readonly double[] _speed = new double[POINTS];

    private class TagDef { public string Code; public string Name; public string Unit; public string Address; public string Type; }
    private readonly List<TagDef> _tags = new()
    {
        new TagDef { Code="temperature", Name="温度", Unit="℃",  Address="DB1.DBD0",  Type="Float" },
        new TagDef { Code="pressure",    Name="压力", Unit="MPa", Address="DB1.DBD4",  Type="Float" },
        new TagDef { Code="speed",       Name="转速", Unit="rpm", Address="DB1.DBW8",  Type="Int16" }
    };

    private int _tick = 0;
    private readonly Random _rnd = new();

    private LineSeries<double> _tempSeries;
    private LineSeries<double> _pressSeries;
    private LineSeries<double> _speedSeries;

    public RealtimeTrendForm()
    {
        InitializeComponent();
        Text = "实时趋势";
        FormBorderStyle = FormBorderStyle.Sizable;
        WindowState = FormWindowState.Maximized;
    }

    private void RealtimeTrendForm_Load(object sender, EventArgs e)
    {
        InitializeCharts();

        cmbInterval.SelectedIndex = 0;
        tmrRefresh.Interval = 1000;
        tmrRefresh.Start();
    }

    private void InitializeCharts()
    {
        _tempSeries = new LineSeries<double>
        {
            Name = "温度",
            Values = new List<double>(_temp),
            Stroke = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SkiaSharp.SKColors.Red, 2),
            Fill = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SkiaSharp.SKColors.Red.WithAlpha(20)),
            GeometrySize = 0
        };

        _pressSeries = new LineSeries<double>
        {
            Name = "压力",
            Values = new List<double>(_press),
            Stroke = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SkiaSharp.SKColors.DodgerBlue, 2),
            Fill = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SkiaSharp.SKColors.DodgerBlue.WithAlpha(20)),
            GeometrySize = 0
        };

        _speedSeries = new LineSeries<double>
        {
            Name = "转速",
            Values = new List<double>(_speed),
            Stroke = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SkiaSharp.SKColors.LimeGreen, 2),
            Fill = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SkiaSharp.SKColors.LimeGreen.WithAlpha(20)),
            GeometrySize = 0
        };

        chartTemp.Series = new ISeries[] { _tempSeries };
        chartTemp.XAxes = new[] { new Axis 
        { 
            Name = "采样点",
            Labels = GetXLabels(POINTS),
            TextSize = 14,
            LabelsPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.White),
            TicksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.LightGray),
            SubticksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.LightGray)
        } };
        chartTemp.YAxes = new[] { new Axis 
        { 
            Name = "温度(℃)", 
            TextSize = 14, 
            MinLimit = 0, 
            MaxLimit = 100,
            LabelsPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.White),
            TicksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.LightGray),
            SubticksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.LightGray)
        } };
        chartTemp.LegendPosition = LiveChartsCore.Measure.LegendPosition.Top;
        chartTemp.LegendTextSize = 24;

        chartPress.Series = new ISeries[] { _pressSeries };
        chartPress.XAxes = new[] { new Axis 
        { 
            Name = "采样点",
            Labels = GetXLabels(POINTS),
            TextSize = 14,
            LabelsPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.White),
            TicksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.LightGray),
            SubticksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.LightGray)
        } };
        chartPress.YAxes = new[] { new Axis 
        { 
            Name = "压力(MPa)", 
            TextSize = 14, 
            MinLimit = 0, 
            MaxLimit = 5,
            LabelsPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.White),
            TicksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.LightGray),
            SubticksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.LightGray)
        } };
        chartPress.LegendPosition = LiveChartsCore.Measure.LegendPosition.Top;
        chartPress.LegendTextSize = 24;

        chartSpeed.Series = new ISeries[] { _speedSeries };
        chartSpeed.XAxes = new[] { new Axis 
        { 
            Name = "采样点",
            Labels = GetXLabels(POINTS),
            TextSize = 14,
            LabelsPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.White),
            TicksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.LightGray),
            SubticksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.LightGray)
        } };
        chartSpeed.YAxes = new[] { new Axis 
        { 
            Name = "转速(rpm)", 
            TextSize = 14, 
            MinLimit = 800, 
            MaxLimit = 1600,
            LabelsPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.White),
            TicksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.LightGray),
            SubticksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.LightGray)
        } };
        chartSpeed.LegendPosition = LiveChartsCore.Measure.LegendPosition.Top;
        chartSpeed.LegendTextSize = 24;
    }

    private void RefreshData()
    {
        _tick++;
        double t = 0, p = 0, s = 0;

        try
        {
            if (Global.UseMockData)
            {
                t = Simulate(_tags[0].Code);
                p = Simulate(_tags[1].Code);
                s = Simulate(_tags[2].Code);
            }
            else if (Global.PlcService != null && Global.PlcService.IsConnected)
            {
                t = Global.PlcService.ReadFloat(_tags[0].Address).Content;
                p = Global.PlcService.ReadFloat(_tags[1].Address).Content;
                s = Global.PlcService.ReadInt16(_tags[2].Address).Content;
            }
        }
        catch (Exception ex)
        {
            _logger.Warn($"[趋势] 采集异常: {ex.Message}");
            if (Global.UseMockData)
            {
                t = Simulate(_tags[0].Code);
                p = Simulate(_tags[1].Code);
                s = Simulate(_tags[2].Code);
            }
        }

        ShiftAndAppend(_temp, t);
        ShiftAndAppend(_press, p);
        ShiftAndAppend(_speed, s);

        lblTemp.Text = t.ToString("F2");
        lblPress.Text = p.ToString("F3");
        lblSpeed.Text = s.ToString("F0");

        UpdateCharts();

        SaveHistory(t, p, s);
    }

    private void UpdateCharts()
    {
        _tempSeries.Values = new List<double>(_temp);
        _pressSeries.Values = new List<double>(_press);
        _speedSeries.Values = new List<double>(_speed);

        chartTemp.Invalidate();
        chartPress.Invalidate();
        chartSpeed.Invalidate();
    }

    private double Simulate(string code)
    {
        double phase = _tick * 0.1;
        return code switch
        {
            "temperature" => 50 + 20 * Math.Sin(phase) + _rnd.Next(-2, 3),
            "pressure"    => 1.5 + 0.5 * Math.Sin(phase * 0.7) + _rnd.NextDouble() * 0.1,
            "speed"       => 1200 + 100 * Math.Sin(phase * 0.5) + _rnd.Next(-10, 11),
            _ => 0
        };
    }

    private static void ShiftAndAppend(double[] arr, double v)
    {
        Array.Copy(arr, 1, arr, 0, arr.Length - 1);
        arr[arr.Length - 1] = v;
    }

    private void SaveHistory(double t, double p, double s)
    {
        Task.Run(() =>
        {
            try
            {
                using var db = SqlSugarContext.Instance.NewClient();
                var now = DateTime.Now;
                db.Insertable(new Entities.HistoryData { TagCode = "temperature", TagName = "温度", Value = t.ToString("F2"), Unit = "℃",  RecordTime = now }).ExecuteCommand();
                db.Insertable(new Entities.HistoryData { TagCode = "pressure",    TagName = "压力", Value = p.ToString("F3"), Unit = "MPa", RecordTime = now }).ExecuteCommand();
                db.Insertable(new Entities.HistoryData { TagCode = "speed",       TagName = "转速", Value = s.ToString("F0"), Unit = "rpm", RecordTime = now }).ExecuteCommand();
            }
            catch (Exception ex)
            {
                _logger.Warn($"[趋势] 历史数据保存失败: {ex.Message}");
            }
        });
    }

    private void tmrRefresh_Tick(object sender, EventArgs e) => RefreshData();

    private void cmbInterval_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cmbInterval.SelectedItem == null) return;
        int ms = int.Parse(cmbInterval.SelectedItem.ToString()!);
        tmrRefresh.Interval = ms;
    }

    private void btnPause_Click(object sender, EventArgs e)
    {
        if (tmrRefresh.Enabled)
        {
            tmrRefresh.Stop();
            btnPause.Text = "继续";
        }
        else
        {
            tmrRefresh.Start();
            btnPause.Text = "暂停";
        }
    }

    private void btnTemp_Click(object sender, EventArgs e)
    {
        chartTemp.Visible = true;
        chartPress.Visible = false;
        chartSpeed.Visible = false;
    }

    private void btnPress_Click(object sender, EventArgs e)
    {
        chartTemp.Visible = false;
        chartPress.Visible = true;
        chartSpeed.Visible = false;
    }

    private void btnSpeed_Click(object sender, EventArgs e)
    {
        chartTemp.Visible = false;
        chartPress.Visible = false;
        chartSpeed.Visible = true;
    }

    private void RealtimeTrendForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        tmrRefresh.Stop();
    }

    private List<string> GetXLabels(int count)
    {
        var labels = new List<string>();
        for (int i = 0; i < count; i += 10)
        {
            labels.Add(i.ToString());
        }
        return labels;
    }
}