namespace WinFormsAI.Forms;

partial class RealtimeTrendForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend skDefaultLegend1 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend();
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RealtimeTrendForm));
        LiveChartsCore.Drawing.Padding padding1 = new LiveChartsCore.Drawing.Padding();
        LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip skDefaultTooltip1 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip();
        LiveChartsCore.Drawing.Padding padding2 = new LiveChartsCore.Drawing.Padding();
        LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend skDefaultLegend2 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend();
        LiveChartsCore.Drawing.Padding padding3 = new LiveChartsCore.Drawing.Padding();
        LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip skDefaultTooltip2 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip();
        LiveChartsCore.Drawing.Padding padding4 = new LiveChartsCore.Drawing.Padding();
        LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend skDefaultLegend3 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend();
        LiveChartsCore.Drawing.Padding padding5 = new LiveChartsCore.Drawing.Padding();
        LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip skDefaultTooltip3 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip();
        LiveChartsCore.Drawing.Padding padding6 = new LiveChartsCore.Drawing.Padding();
        panelTop = new Panel();
        btnSpeed = new Button();
        btnPress = new Button();
        btnTemp = new Button();
        lblTitle = new Label();
        lblT1 = new Label();
        lblTemp = new Label();
        lblT2 = new Label();
        lblPress = new Label();
        lblT3 = new Label();
        lblSpeed = new Label();
        lblInterval = new Label();
        cmbInterval = new ComboBox();
        btnPause = new Button();
        chartTemp = new LiveChartsCore.SkiaSharpView.WinForms.CartesianChart();
        chartPress = new LiveChartsCore.SkiaSharpView.WinForms.CartesianChart();
        chartSpeed = new LiveChartsCore.SkiaSharpView.WinForms.CartesianChart();
        tmrRefresh = new System.Windows.Forms.Timer(components);
        panelTop.SuspendLayout();
        SuspendLayout();
        // 
        // panelTop
        // 
        panelTop.BackColor = Color.FromArgb(45, 60, 90);
        panelTop.Controls.Add(btnSpeed);
        panelTop.Controls.Add(btnPress);
        panelTop.Controls.Add(btnTemp);
        panelTop.Controls.Add(lblTitle);
        panelTop.Controls.Add(lblT1);
        panelTop.Controls.Add(lblTemp);
        panelTop.Controls.Add(lblT2);
        panelTop.Controls.Add(lblPress);
        panelTop.Controls.Add(lblT3);
        panelTop.Controls.Add(lblSpeed);
        panelTop.Controls.Add(lblInterval);
        panelTop.Controls.Add(cmbInterval);
        panelTop.Controls.Add(btnPause);
        panelTop.Dock = DockStyle.Top;
        panelTop.Location = new Point(0, 0);
        panelTop.Margin = new Padding(6, 5, 6, 5);
        panelTop.Name = "panelTop";
        panelTop.Size = new Size(1857, 115);
        panelTop.TabIndex = 0;
        // 
        // btnSpeed
        // 
        btnSpeed.FlatStyle = FlatStyle.Flat;
        btnSpeed.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        btnSpeed.ForeColor = Color.LimeGreen;
        btnSpeed.Location = new Point(1021, 58);
        btnSpeed.Margin = new Padding(6, 5, 6, 5);
        btnSpeed.Name = "btnSpeed";
        btnSpeed.Size = new Size(149, 49);
        btnSpeed.TabIndex = 14;
        btnSpeed.Text = "转速";
        btnSpeed.UseVisualStyleBackColor = true;
        btnSpeed.Click += btnSpeed_Click;
        // 
        // btnPress
        // 
        btnPress.FlatStyle = FlatStyle.Flat;
        btnPress.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        btnPress.ForeColor = Color.DodgerBlue;
        btnPress.Location = new Point(854, 58);
        btnPress.Margin = new Padding(6, 5, 6, 5);
        btnPress.Name = "btnPress";
        btnPress.Size = new Size(149, 49);
        btnPress.TabIndex = 13;
        btnPress.Text = "压力";
        btnPress.UseVisualStyleBackColor = true;
        btnPress.Click += btnPress_Click;
        // 
        // btnTemp
        // 
        btnTemp.FlatStyle = FlatStyle.Flat;
        btnTemp.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        btnTemp.ForeColor = Color.Red;
        btnTemp.Location = new Point(687, 58);
        btnTemp.Margin = new Padding(6, 5, 6, 5);
        btnTemp.Name = "btnTemp";
        btnTemp.Size = new Size(149, 49);
        btnTemp.TabIndex = 12;
        btnTemp.Text = "温度";
        btnTemp.UseVisualStyleBackColor = true;
        btnTemp.Click += btnTemp_Click;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("微软雅黑", 12F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(22, 16);
        lblTitle.Margin = new Padding(6, 0, 6, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(185, 37);
        lblTitle.TabIndex = 15;
        lblTitle.Text = "实时趋势曲线";
        // 
        // lblT1
        // 
        lblT1.AutoSize = true;
        lblT1.Font = new Font("微软雅黑", 9F);
        lblT1.ForeColor = Color.Red;
        lblT1.Location = new Point(297, 23);
        lblT1.Margin = new Padding(6, 0, 6, 0);
        lblT1.Name = "lblT1";
        lblT1.Size = new Size(59, 28);
        lblT1.TabIndex = 16;
        lblT1.Text = "温度:";
        // 
        // lblTemp
        // 
        lblTemp.AutoSize = true;
        lblTemp.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        lblTemp.ForeColor = Color.Red;
        lblTemp.Location = new Point(381, 23);
        lblTemp.Margin = new Padding(6, 0, 6, 0);
        lblTemp.Name = "lblTemp";
        lblTemp.Size = new Size(57, 28);
        lblTemp.TabIndex = 17;
        lblTemp.Text = "0.00";
        // 
        // lblT2
        // 
        lblT2.AutoSize = true;
        lblT2.Font = new Font("微软雅黑", 9F);
        lblT2.ForeColor = Color.DodgerBlue;
        lblT2.Location = new Point(501, 23);
        lblT2.Margin = new Padding(6, 0, 6, 0);
        lblT2.Name = "lblT2";
        lblT2.Size = new Size(59, 28);
        lblT2.TabIndex = 18;
        lblT2.Text = "压力:";
        // 
        // lblPress
        // 
        lblPress.AutoSize = true;
        lblPress.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        lblPress.ForeColor = Color.DodgerBlue;
        lblPress.Location = new Point(585, 23);
        lblPress.Margin = new Padding(6, 0, 6, 0);
        lblPress.Name = "lblPress";
        lblPress.Size = new Size(70, 28);
        lblPress.TabIndex = 19;
        lblPress.Text = "0.000";
        // 
        // lblT3
        // 
        lblT3.AutoSize = true;
        lblT3.Font = new Font("微软雅黑", 9F);
        lblT3.ForeColor = Color.LimeGreen;
        lblT3.Location = new Point(724, 23);
        lblT3.Margin = new Padding(6, 0, 6, 0);
        lblT3.Name = "lblT3";
        lblT3.Size = new Size(59, 28);
        lblT3.TabIndex = 20;
        lblT3.Text = "转速:";
        // 
        // lblSpeed
        // 
        lblSpeed.AutoSize = true;
        lblSpeed.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        lblSpeed.ForeColor = Color.LimeGreen;
        lblSpeed.Location = new Point(808, 23);
        lblSpeed.Margin = new Padding(6, 0, 6, 0);
        lblSpeed.Name = "lblSpeed";
        lblSpeed.Size = new Size(25, 28);
        lblSpeed.TabIndex = 21;
        lblSpeed.Text = "0";
        // 
        // lblInterval
        // 
        lblInterval.AutoSize = true;
        lblInterval.Font = new Font("微软雅黑", 9F);
        lblInterval.ForeColor = Color.White;
        lblInterval.Location = new Point(1226, 23);
        lblInterval.Margin = new Padding(6, 0, 6, 0);
        lblInterval.Name = "lblInterval";
        lblInterval.Size = new Size(103, 28);
        lblInterval.TabIndex = 22;
        lblInterval.Text = "采样(ms):";
        // 
        // cmbInterval
        // 
        cmbInterval.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbInterval.Items.AddRange(new object[] { "1000", "500", "2000", "5000" });
        cmbInterval.Location = new Point(1356, 16);
        cmbInterval.Margin = new Padding(6, 5, 6, 5);
        cmbInterval.Name = "cmbInterval";
        cmbInterval.Size = new Size(145, 36);
        cmbInterval.TabIndex = 23;
        cmbInterval.SelectedIndexChanged += cmbInterval_SelectedIndexChanged;
        // 
        // btnPause
        // 
        btnPause.Location = new Point(1541, 13);
        btnPause.Margin = new Padding(6, 5, 6, 5);
        btnPause.Name = "btnPause";
        btnPause.Size = new Size(130, 46);
        btnPause.TabIndex = 24;
        btnPause.Text = "暂停";
        btnPause.UseVisualStyleBackColor = true;
        btnPause.Click += btnPause_Click;
        // 
        // chartTemp
        // 
        chartTemp.AutoUpdateEnabled = true;
        chartTemp.ChartTheme = null;
        chartTemp.Dock = DockStyle.Fill;
        skDefaultLegend1.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
        skDefaultLegend1.Content = null;
        skDefaultLegend1.IsValid = true;
        skDefaultLegend1.Opacity = 1F;
        padding1.Bottom = 0F;
        padding1.Left = 0F;
        padding1.Right = 0F;
        padding1.Top = 0F;
        skDefaultLegend1.Padding = padding1;
        skDefaultLegend1.RemoveOnCompleted = false;
        skDefaultLegend1.RotateTransform = 0F;
        skDefaultLegend1.X = 0F;
        skDefaultLegend1.Y = 0F;
        chartTemp.Legend = skDefaultLegend1;
        chartTemp.Location = new Point(0, 115);
        chartTemp.Margin = new Padding(6, 5, 6, 5);
        chartTemp.MatchAxesScreenDataRatio = false;
        chartTemp.Name = "chartTemp";
        chartTemp.Size = new Size(1857, 923);
        chartTemp.TabIndex = 1;
        skDefaultTooltip1.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
        skDefaultTooltip1.Content = null;
        skDefaultTooltip1.IsValid = true;
        skDefaultTooltip1.Opacity = 1F;
        padding2.Bottom = 0F;
        padding2.Left = 0F;
        padding2.Right = 0F;
        padding2.Top = 0F;
        skDefaultTooltip1.Padding = padding2;
        skDefaultTooltip1.RemoveOnCompleted = false;
        skDefaultTooltip1.RotateTransform = 0F;
        skDefaultTooltip1.Wedge = 10;
        skDefaultTooltip1.X = 0F;
        skDefaultTooltip1.Y = 0F;
        chartTemp.Tooltip = skDefaultTooltip1;
        chartTemp.TooltipFindingStrategy = LiveChartsCore.Measure.TooltipFindingStrategy.Automatic;
        chartTemp.UpdaterThrottler = TimeSpan.Parse("00:00:00.0500000");
        // 
        // chartPress
        // 
        chartPress.AutoUpdateEnabled = true;
        chartPress.ChartTheme = null;
        chartPress.Dock = DockStyle.Fill;
        skDefaultLegend2.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
        skDefaultLegend2.Content = null;
        skDefaultLegend2.IsValid = true;
        skDefaultLegend2.Opacity = 1F;
        padding3.Bottom = 0F;
        padding3.Left = 0F;
        padding3.Right = 0F;
        padding3.Top = 0F;
        skDefaultLegend2.Padding = padding3;
        skDefaultLegend2.RemoveOnCompleted = false;
        skDefaultLegend2.RotateTransform = 0F;
        skDefaultLegend2.X = 0F;
        skDefaultLegend2.Y = 0F;
        chartPress.Legend = skDefaultLegend2;
        chartPress.Location = new Point(0, 115);
        chartPress.Margin = new Padding(6, 5, 6, 5);
        chartPress.MatchAxesScreenDataRatio = false;
        chartPress.Name = "chartPress";
        chartPress.Size = new Size(1857, 923);
        chartPress.TabIndex = 2;
        skDefaultTooltip2.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
        skDefaultTooltip2.Content = null;
        skDefaultTooltip2.IsValid = true;
        skDefaultTooltip2.Opacity = 1F;
        padding4.Bottom = 0F;
        padding4.Left = 0F;
        padding4.Right = 0F;
        padding4.Top = 0F;
        skDefaultTooltip2.Padding = padding4;
        skDefaultTooltip2.RemoveOnCompleted = false;
        skDefaultTooltip2.RotateTransform = 0F;
        skDefaultTooltip2.Wedge = 10;
        skDefaultTooltip2.X = 0F;
        skDefaultTooltip2.Y = 0F;
        chartPress.Tooltip = skDefaultTooltip2;
        chartPress.TooltipFindingStrategy = LiveChartsCore.Measure.TooltipFindingStrategy.Automatic;
        chartPress.UpdaterThrottler = TimeSpan.Parse("00:00:00.0500000");
        chartPress.Visible = false;
        // 
        // chartSpeed
        // 
        chartSpeed.AccessibleRole = AccessibleRole.Clock;
        chartSpeed.AutoUpdateEnabled = true;
        chartSpeed.ChartTheme = null;
        chartSpeed.Dock = DockStyle.Fill;
        skDefaultLegend3.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
        skDefaultLegend3.Content = null;
        skDefaultLegend3.IsValid = true;
        skDefaultLegend3.Opacity = 1F;
        padding5.Bottom = 0F;
        padding5.Left = 0F;
        padding5.Right = 0F;
        padding5.Top = 0F;
        skDefaultLegend3.Padding = padding5;
        skDefaultLegend3.RemoveOnCompleted = false;
        skDefaultLegend3.RotateTransform = 0F;
        skDefaultLegend3.X = 0F;
        skDefaultLegend3.Y = 0F;
        chartSpeed.Legend = skDefaultLegend3;
        chartSpeed.Location = new Point(0, 115);
        chartSpeed.Margin = new Padding(6, 5, 6, 5);
        chartSpeed.MatchAxesScreenDataRatio = false;
        chartSpeed.Name = "chartSpeed";
        chartSpeed.Size = new Size(1857, 923);
        chartSpeed.TabIndex = 3;
        skDefaultTooltip3.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
        skDefaultTooltip3.Content = null;
        skDefaultTooltip3.IsValid = true;
        skDefaultTooltip3.Opacity = 1F;
        padding6.Bottom = 0F;
        padding6.Left = 0F;
        padding6.Right = 0F;
        padding6.Top = 0F;
        skDefaultTooltip3.Padding = padding6;
        skDefaultTooltip3.RemoveOnCompleted = false;
        skDefaultTooltip3.RotateTransform = 0F;
        skDefaultTooltip3.Wedge = 10;
        skDefaultTooltip3.X = 0F;
        skDefaultTooltip3.Y = 0F;
        chartSpeed.Tooltip = skDefaultTooltip3;
        chartSpeed.TooltipFindingStrategy = LiveChartsCore.Measure.TooltipFindingStrategy.Automatic;
        chartSpeed.UpdaterThrottler = TimeSpan.Parse("00:00:00.0500000");
        chartSpeed.Visible = false;
        // 
        // tmrRefresh
        // 
        tmrRefresh.Tick += tmrRefresh_Tick;
        // 
        // RealtimeTrendForm
        // 
        AutoScaleDimensions = new SizeF(13F, 28F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(1857, 1038);
        Controls.Add(chartSpeed);
        Controls.Add(chartPress);
        Controls.Add(chartTemp);
        Controls.Add(panelTop);
        Margin = new Padding(6, 5, 6, 5);
        Name = "RealtimeTrendForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "实时趋势";
        FormClosing += RealtimeTrendForm_FormClosing;
        Load += RealtimeTrendForm_Load;
        panelTop.ResumeLayout(false);
        panelTop.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel panelTop;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblT1;
    private System.Windows.Forms.Label lblTemp;
    private System.Windows.Forms.Label lblT2;
    private System.Windows.Forms.Label lblPress;
    private System.Windows.Forms.Label lblT3;
    private System.Windows.Forms.Label lblSpeed;
    private System.Windows.Forms.Label lblInterval;
    private System.Windows.Forms.ComboBox cmbInterval;
    private System.Windows.Forms.Button btnPause;
    private System.Windows.Forms.Button btnTemp;
    private System.Windows.Forms.Button btnPress;
    private System.Windows.Forms.Button btnSpeed;
    private LiveChartsCore.SkiaSharpView.WinForms.CartesianChart chartTemp;
    private LiveChartsCore.SkiaSharpView.WinForms.CartesianChart chartPress;
    private LiveChartsCore.SkiaSharpView.WinForms.CartesianChart chartSpeed;
    private System.Windows.Forms.Timer tmrRefresh;
}