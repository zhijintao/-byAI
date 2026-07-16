namespace WinFormsAI.Forms;

partial class DashboardForm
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
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend skDefaultLegend1 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend();
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DashboardForm));
        LiveChartsCore.Drawing.Padding padding1 = new LiveChartsCore.Drawing.Padding();
        LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip skDefaultTooltip1 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip();
        LiveChartsCore.Drawing.Padding padding2 = new LiveChartsCore.Drawing.Padding();
        panelHeader = new Panel();
        lblHeader = new Label();
        lblClock = new Label();
        btnClose = new Button();
        panelLeds = new Panel();
        ledRun = new Panel();
        ledMotor = new Panel();
        ledEstop = new Panel();
        ledPlc = new Panel();
        lblLedRun = new Label();
        lblLedMotor = new Label();
        lblLedEstop = new Label();
        lblLedPlc = new Label();
        panelGauges = new Panel();
        grpCount = new Panel();
        lblCountTitle = new Label();
        lblCount = new Label();
        lblRateTitle = new Label();
        lblRate = new Label();
        progressBar1 = new ProgressBar();
        lblTargetTitle = new Label();
        lblTarget = new Label();
        grpTemp = new Panel();
        lblTempTitle = new Label();
        lblTemp = new Label();
        grpPress = new Panel();
        lblPressTitle = new Label();
        lblPress = new Label();
        grpSpeed = new Panel();
        lblSpeedTitle = new Label();
        lblSpeed = new Label();
        panelRight = new Panel();
        grpAlarm = new Panel();
        dgvAlarm = new DataGridView();
        colAlarmTime = new DataGridViewTextBoxColumn();
        colAlarmDesc = new DataGridViewTextBoxColumn();
        colAlarmLevel = new DataGridViewTextBoxColumn();
        colAlarmState = new DataGridViewTextBoxColumn();
        panelChart = new Panel();
        cartesianChart = new LiveChartsCore.SkiaSharpView.WinForms.CartesianChart();
        tmrRefresh = new System.Windows.Forms.Timer(components);
        tmrAlarm = new System.Windows.Forms.Timer(components);
        panelHeader.SuspendLayout();
        panelLeds.SuspendLayout();
        panelGauges.SuspendLayout();
        grpCount.SuspendLayout();
        grpTemp.SuspendLayout();
        grpPress.SuspendLayout();
        grpSpeed.SuspendLayout();
        panelRight.SuspendLayout();
        grpAlarm.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAlarm).BeginInit();
        panelChart.SuspendLayout();
        SuspendLayout();
        // 
        // panelHeader
        // 
        panelHeader.BackColor = Color.FromArgb(20, 35, 60);
        panelHeader.Controls.Add(lblHeader);
        panelHeader.Controls.Add(lblClock);
        panelHeader.Controls.Add(btnClose);
        panelHeader.Dock = DockStyle.Top;
        panelHeader.Location = new Point(0, 0);
        panelHeader.Margin = new Padding(6, 5, 6, 5);
        panelHeader.Name = "panelHeader";
        panelHeader.Size = new Size(2448, 99);
        panelHeader.TabIndex = 4;
        // 
        // lblHeader
        // 
        lblHeader.AutoSize = true;
        lblHeader.Font = new Font("微软雅黑", 18F, FontStyle.Bold);
        lblHeader.ForeColor = Color.White;
        lblHeader.Location = new Point(37, 25);
        lblHeader.Margin = new Padding(6, 0, 6, 0);
        lblHeader.Name = "lblHeader";
        lblHeader.Size = new Size(550, 56);
        lblHeader.TabIndex = 0;
        lblHeader.Text = "WinFormsAI 工业大屏看板";
        // 
        // lblClock
        // 
        lblClock.AutoSize = true;
        lblClock.Font = new Font("微软雅黑", 14F);
        lblClock.ForeColor = Color.DodgerBlue;
        lblClock.Location = new Point(1671, 30);
        lblClock.Margin = new Padding(6, 0, 6, 0);
        lblClock.Name = "lblClock";
        lblClock.Size = new Size(339, 43);
        lblClock.TabIndex = 1;
        lblClock.Text = "2026-07-16 14:47:00";
        // 
        // btnClose
        // 
        btnClose.BackColor = Color.FromArgb(200, 150, 50);
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("微软雅黑", 9F);
        btnClose.ForeColor = Color.White;
        btnClose.Location = new Point(2117, 25);
        btnClose.Margin = new Padding(6, 5, 6, 5);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(111, 49);
        btnClose.TabIndex = 2;
        btnClose.Text = "暂停";
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;
        // 
        // panelLeds
        // 
        panelLeds.BackColor = Color.FromArgb(15, 28, 48);
        panelLeds.Controls.Add(ledRun);
        panelLeds.Controls.Add(ledMotor);
        panelLeds.Controls.Add(ledEstop);
        panelLeds.Controls.Add(ledPlc);
        panelLeds.Controls.Add(lblLedRun);
        panelLeds.Controls.Add(lblLedMotor);
        panelLeds.Controls.Add(lblLedEstop);
        panelLeds.Controls.Add(lblLedPlc);
        panelLeds.Dock = DockStyle.Top;
        panelLeds.Location = new Point(0, 99);
        panelLeds.Margin = new Padding(6, 5, 6, 5);
        panelLeds.Name = "panelLeds";
        panelLeds.Size = new Size(2448, 82);
        panelLeds.TabIndex = 3;
        // 
        // ledRun
        // 
        ledRun.BackColor = Color.LimeGreen;
        ledRun.Location = new Point(37, 25);
        ledRun.Margin = new Padding(6, 5, 6, 5);
        ledRun.Name = "ledRun";
        ledRun.Size = new Size(37, 33);
        ledRun.TabIndex = 0;
        // 
        // ledMotor
        // 
        ledMotor.BackColor = Color.LimeGreen;
        ledMotor.Location = new Point(297, 25);
        ledMotor.Margin = new Padding(6, 5, 6, 5);
        ledMotor.Name = "ledMotor";
        ledMotor.Size = new Size(37, 33);
        ledMotor.TabIndex = 2;
        // 
        // ledEstop
        // 
        ledEstop.BackColor = Color.LimeGreen;
        ledEstop.Location = new Point(520, 25);
        ledEstop.Margin = new Padding(6, 5, 6, 5);
        ledEstop.Name = "ledEstop";
        ledEstop.Size = new Size(37, 33);
        ledEstop.TabIndex = 4;
        // 
        // ledPlc
        // 
        ledPlc.BackColor = Color.Red;
        ledPlc.Location = new Point(743, 25);
        ledPlc.Margin = new Padding(6, 5, 6, 5);
        ledPlc.Name = "ledPlc";
        ledPlc.Size = new Size(37, 33);
        ledPlc.TabIndex = 6;
        // 
        // lblLedRun
        // 
        lblLedRun.AutoSize = true;
        lblLedRun.Font = new Font("微软雅黑", 11F);
        lblLedRun.ForeColor = Color.White;
        lblLedRun.Location = new Point(86, 25);
        lblLedRun.Margin = new Padding(6, 0, 6, 0);
        lblLedRun.Name = "lblLedRun";
        lblLedRun.Size = new Size(78, 34);
        lblLedRun.TabIndex = 1;
        lblLedRun.Text = "运行状态";
        // 
        // lblLedMotor
        // 
        lblLedMotor.AutoSize = true;
        lblLedMotor.Font = new Font("微软雅黑", 11F);
        lblLedMotor.ForeColor = Color.White;
        lblLedMotor.Location = new Point(346, 25);
        lblLedMotor.Margin = new Padding(6, 0, 6, 0);
        lblLedMotor.Name = "lblLedMotor";
        lblLedMotor.Size = new Size(78, 34);
        lblLedMotor.TabIndex = 3;
        lblLedMotor.Text = "电机状态";
        // 
        // lblLedEstop
        // 
        lblLedEstop.AutoSize = true;
        lblLedEstop.Font = new Font("微软雅黑", 11F);
        lblLedEstop.ForeColor = Color.White;
        lblLedEstop.Location = new Point(569, 25);
        lblLedEstop.Margin = new Padding(6, 0, 6, 0);
        lblLedEstop.Name = "lblLedEstop";
        lblLedEstop.Size = new Size(78, 34);
        lblLedEstop.TabIndex = 5;
        lblLedEstop.Text = "急停状态";
        // 
        // lblLedPlc
        // 
        lblLedPlc.AutoSize = true;
        lblLedPlc.Font = new Font("微软雅黑", 11F);
        lblLedPlc.ForeColor = Color.White;
        lblLedPlc.Location = new Point(792, 25);
        lblLedPlc.Margin = new Padding(6, 0, 6, 0);
        lblLedPlc.Name = "lblLedPlc";
        lblLedPlc.Size = new Size(78, 34);
        lblLedPlc.TabIndex = 7;
        lblLedPlc.Text = "PLC连接";
        // 
        // panelGauges
        // 
        panelGauges.BackColor = Color.FromArgb(12, 22, 40);
        panelGauges.Controls.Add(grpCount);
        panelGauges.Controls.Add(grpTemp);
        panelGauges.Controls.Add(grpPress);
        panelGauges.Controls.Add(grpSpeed);
        panelGauges.Dock = DockStyle.Top;
        panelGauges.Location = new Point(0, 181);
        panelGauges.Margin = new Padding(6, 5, 6, 5);
        panelGauges.Name = "panelGauges";
        panelGauges.Size = new Size(2448, 329);
        panelGauges.TabIndex = 2;
        // 
        // grpCount
        // 
        grpCount.BackColor = Color.FromArgb(25, 40, 65);
        grpCount.Controls.Add(lblCountTitle);
        grpCount.Controls.Add(lblCount);
        grpCount.Controls.Add(lblRateTitle);
        grpCount.Controls.Add(lblRate);
        grpCount.Controls.Add(progressBar1);
        grpCount.Controls.Add(lblTargetTitle);
        grpCount.Controls.Add(lblTarget);
        grpCount.Location = new Point(1486, 25);
        grpCount.Margin = new Padding(6, 5, 6, 5);
        grpCount.Name = "grpCount";
        grpCount.Size = new Size(706, 280);
        grpCount.TabIndex = 3;
        // 
        // lblCountTitle
        // 
        lblCountTitle.AutoSize = true;
        lblCountTitle.Font = new Font("微软雅黑", 11F);
        lblCountTitle.ForeColor = Color.White;
        lblCountTitle.Location = new Point(28, 20);
        lblCountTitle.Margin = new Padding(6, 0, 6, 0);
        lblCountTitle.Name = "lblCountTitle";
        lblCountTitle.Size = new Size(78, 34);
        lblCountTitle.TabIndex = 0;
        lblCountTitle.Text = "当前产量";
        // 
        // lblCount
        // 
        lblCount.Font = new Font("Consolas", 48F, FontStyle.Bold);
        lblCount.ForeColor = Color.LimeGreen;
        lblCount.Location = new Point(28, 60);
        lblCount.Margin = new Padding(6, 0, 6, 0);
        lblCount.Name = "lblCount";
        lblCount.Size = new Size(650, 100);
        lblCount.TabIndex = 1;
        lblCount.Text = "0";
        // 
        // lblRateTitle
        // 
        lblRateTitle.AutoSize = true;
        lblRateTitle.Font = new Font("微软雅黑", 10F);
        lblRateTitle.ForeColor = Color.WhiteSmoke;
        lblRateTitle.Location = new Point(28, 170);
        lblRateTitle.Margin = new Padding(6, 0, 6, 0);
        lblRateTitle.Name = "lblRateTitle";
        lblRateTitle.Size = new Size(78, 30);
        lblRateTitle.TabIndex = 2;
        lblRateTitle.Text = "完成率";
        // 
        // lblRate
        // 
        lblRate.AutoSize = true;
        lblRate.Font = new Font("微软雅黑", 14F, FontStyle.Bold);
        lblRate.ForeColor = Color.Yellow;
        lblRate.Location = new Point(120, 170);
        lblRate.Margin = new Padding(6, 0, 6, 0);
        lblRate.Name = "lblRate";
        lblRate.Size = new Size(80, 40);
        lblRate.TabIndex = 3;
        lblRate.Text = "0.0%";
        // 
        // progressBar1
        // 
        progressBar1.Location = new Point(28, 210);
        progressBar1.Margin = new Padding(6, 5, 6, 5);
        progressBar1.Name = "progressBar1";
        progressBar1.Size = new Size(650, 41);
        progressBar1.TabIndex = 4;
        // 
        // lblTargetTitle
        // 
        lblTargetTitle.AutoSize = true;
        lblTargetTitle.Font = new Font("微软雅黑", 10F);
        lblTargetTitle.ForeColor = Color.WhiteSmoke;
        lblTargetTitle.Location = new Point(500, 170);
        lblTargetTitle.Margin = new Padding(6, 0, 6, 0);
        lblTargetTitle.Name = "lblTargetTitle";
        lblTargetTitle.Size = new Size(78, 30);
        lblTargetTitle.TabIndex = 5;
        lblTargetTitle.Text = "目标产量";
        // 
        // lblTarget
        // 
        lblTarget.AutoSize = true;
        lblTarget.Font = new Font("微软雅黑", 14F, FontStyle.Bold);
        lblTarget.ForeColor = Color.White;
        lblTarget.Location = new Point(600, 170);
        lblTarget.Margin = new Padding(6, 0, 6, 0);
        lblTarget.Name = "lblTarget";
        lblTarget.Size = new Size(60, 40);
        lblTarget.TabIndex = 6;
        lblTarget.Text = "0";
        // 
        // grpTemp
        // 
        grpTemp.BackColor = Color.FromArgb(25, 40, 65);
        grpTemp.Controls.Add(lblTempTitle);
        grpTemp.Controls.Add(lblTemp);
        grpTemp.Location = new Point(37, 25);
        grpTemp.Margin = new Padding(6, 5, 6, 5);
        grpTemp.Name = "grpTemp";
        grpTemp.Size = new Size(464, 280);
        grpTemp.TabIndex = 0;
        // 
        // lblTempTitle
        // 
        lblTempTitle.AutoSize = true;
        lblTempTitle.Font = new Font("微软雅黑", 11F);
        lblTempTitle.ForeColor = Color.White;
        lblTempTitle.Location = new Point(28, 20);
        lblTempTitle.Margin = new Padding(6, 0, 6, 0);
        lblTempTitle.Name = "lblTempTitle";
        lblTempTitle.Size = new Size(78, 34);
        lblTempTitle.TabIndex = 0;
        lblTempTitle.Text = "温度(℃)";
        // 
        // lblTemp
        // 
        lblTemp.Font = new Font("Consolas", 36F, FontStyle.Bold);
        lblTemp.ForeColor = Color.Red;
        lblTemp.Location = new Point(28, 60);
        lblTemp.Margin = new Padding(6, 0, 6, 0);
        lblTemp.Name = "lblTemp";
        lblTemp.Size = new Size(400, 80);
        lblTemp.TabIndex = 1;
        lblTemp.Text = "0.0";
        // 
        // grpPress
        // 
        grpPress.BackColor = Color.FromArgb(25, 40, 65);
        grpPress.Controls.Add(lblPressTitle);
        grpPress.Controls.Add(lblPress);
        grpPress.Location = new Point(520, 25);
        grpPress.Margin = new Padding(6, 5, 6, 5);
        grpPress.Name = "grpPress";
        grpPress.Size = new Size(464, 280);
        grpPress.TabIndex = 1;
        // 
        // lblPressTitle
        // 
        lblPressTitle.AutoSize = true;
        lblPressTitle.Font = new Font("微软雅黑", 11F);
        lblPressTitle.ForeColor = Color.White;
        lblPressTitle.Location = new Point(28, 20);
        lblPressTitle.Margin = new Padding(6, 0, 6, 0);
        lblPressTitle.Name = "lblPressTitle";
        lblPressTitle.Size = new Size(90, 34);
        lblPressTitle.TabIndex = 0;
        lblPressTitle.Text = "压力(MPa)";
        // 
        // lblPress
        // 
        lblPress.Font = new Font("Consolas", 36F, FontStyle.Bold);
        lblPress.ForeColor = Color.DodgerBlue;
        lblPress.Location = new Point(28, 60);
        lblPress.Margin = new Padding(6, 0, 6, 0);
        lblPress.Name = "lblPress";
        lblPress.Size = new Size(400, 80);
        lblPress.TabIndex = 1;
        lblPress.Text = "0.00";
        // 
        // grpSpeed
        // 
        grpSpeed.BackColor = Color.FromArgb(25, 40, 65);
        grpSpeed.Controls.Add(lblSpeedTitle);
        grpSpeed.Controls.Add(lblSpeed);
        grpSpeed.Location = new Point(1003, 25);
        grpSpeed.Margin = new Padding(6, 5, 6, 5);
        grpSpeed.Name = "grpSpeed";
        grpSpeed.Size = new Size(464, 280);
        grpSpeed.TabIndex = 2;
        // 
        // lblSpeedTitle
        // 
        lblSpeedTitle.AutoSize = true;
        lblSpeedTitle.Font = new Font("微软雅黑", 11F);
        lblSpeedTitle.ForeColor = Color.White;
        lblSpeedTitle.Location = new Point(28, 20);
        lblSpeedTitle.Margin = new Padding(6, 0, 6, 0);
        lblSpeedTitle.Name = "lblSpeedTitle";
        lblSpeedTitle.Size = new Size(84, 34);
        lblSpeedTitle.TabIndex = 0;
        lblSpeedTitle.Text = "转速(rpm)";
        // 
        // lblSpeed
        // 
        lblSpeed.Font = new Font("Consolas", 36F, FontStyle.Bold);
        lblSpeed.ForeColor = Color.LimeGreen;
        lblSpeed.Location = new Point(28, 60);
        lblSpeed.Margin = new Padding(6, 0, 6, 0);
        lblSpeed.Name = "lblSpeed";
        lblSpeed.Size = new Size(400, 80);
        lblSpeed.TabIndex = 1;
        lblSpeed.Text = "0";
        // 
        // panelRight
        // 
        panelRight.BackColor = Color.FromArgb(12, 22, 40);
        panelRight.Controls.Add(grpAlarm);
        panelRight.Dock = DockStyle.Right;
        panelRight.Location = new Point(1594, 510);
        panelRight.Margin = new Padding(6, 5, 6, 5);
        panelRight.Name = "panelRight";
        panelRight.Size = new Size(854, 958);
        panelRight.TabIndex = 1;
        // 
        // grpAlarm
        // 
        grpAlarm.BackColor = Color.FromArgb(20, 35, 60);
        grpAlarm.Controls.Add(dgvAlarm);
        grpAlarm.Dock = DockStyle.Fill;
        grpAlarm.Location = new Point(0, 0);
        grpAlarm.Margin = new Padding(6, 5, 6, 5);
        grpAlarm.Name = "grpAlarm";
        grpAlarm.Size = new Size(854, 958);
        grpAlarm.TabIndex = 0;
        // 
        // dgvAlarm
        // 
        dgvAlarm.AllowUserToAddRows = false;
        dgvAlarm.BackgroundColor = Color.FromArgb(20, 35, 60);
        dgvAlarm.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(30, 50, 80);
        dataGridViewCellStyle1.Font = new Font("微软雅黑", 9.5F, FontStyle.Bold);
        dataGridViewCellStyle1.ForeColor = Color.White;
        dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
        dgvAlarm.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        dgvAlarm.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvAlarm.Columns.AddRange(new DataGridViewColumn[] { colAlarmTime, colAlarmDesc, colAlarmLevel, colAlarmState });
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(20, 35, 60);
        dataGridViewCellStyle2.Font = new Font("Microsoft YaHei UI", 9F);
        dataGridViewCellStyle2.ForeColor = Color.White;
        dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(80, 160, 255);
        dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
        dgvAlarm.DefaultCellStyle = dataGridViewCellStyle2;
        dgvAlarm.Dock = DockStyle.Fill;
        dgvAlarm.EnableHeadersVisualStyles = false;
        dgvAlarm.GridColor = Color.FromArgb(50, 70, 100);
        dgvAlarm.Location = new Point(0, 0);
        dgvAlarm.Margin = new Padding(6, 5, 6, 5);
        dgvAlarm.Name = "dgvAlarm";
        dgvAlarm.ReadOnly = true;
        dgvAlarm.RowHeadersVisible = false;
        dgvAlarm.RowHeadersWidth = 72;
        dgvAlarm.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAlarm.Size = new Size(854, 958);
        dgvAlarm.TabIndex = 1;
        // 
        // colAlarmTime
        // 
        colAlarmTime.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colAlarmTime.DataPropertyName = "TriggerTime";
        colAlarmTime.HeaderText = "时间";
        colAlarmTime.MinimumWidth = 9;
        colAlarmTime.Name = "colAlarmTime";
        colAlarmTime.ReadOnly = true;
        colAlarmTime.Width = 101;
        // 
        // colAlarmDesc
        // 
        colAlarmDesc.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colAlarmDesc.DataPropertyName = "AlarmDesc";
        colAlarmDesc.HeaderText = "报警描述";
        colAlarmDesc.MinimumWidth = 9;
        colAlarmDesc.Name = "colAlarmDesc";
        colAlarmDesc.ReadOnly = true;
        // 
        // colAlarmLevel
        // 
        colAlarmLevel.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colAlarmLevel.DataPropertyName = "Level";
        colAlarmLevel.HeaderText = "等级";
        colAlarmLevel.MinimumWidth = 9;
        colAlarmLevel.Name = "colAlarmLevel";
        colAlarmLevel.ReadOnly = true;
        colAlarmLevel.Width = 101;
        // 
        // colAlarmState
        // 
        colAlarmState.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colAlarmState.DataPropertyName = "State";
        colAlarmState.HeaderText = "状态";
        colAlarmState.MinimumWidth = 9;
        colAlarmState.Name = "colAlarmState";
        colAlarmState.ReadOnly = true;
        colAlarmState.Width = 101;
        // 
        // panelChart
        // 
        panelChart.BackColor = Color.FromArgb(12, 22, 40);
        panelChart.Controls.Add(cartesianChart);
        panelChart.Dock = DockStyle.Fill;
        panelChart.Location = new Point(0, 510);
        panelChart.Margin = new Padding(6, 5, 6, 5);
        panelChart.Name = "panelChart";
        panelChart.Size = new Size(1594, 958);
        panelChart.TabIndex = 0;
        // 
        // cartesianChart
        // 
        cartesianChart.AutoUpdateEnabled = true;
        cartesianChart.BackColor = Color.FromArgb(12, 22, 40);
        cartesianChart.ChartTheme = null;
        cartesianChart.Dock = DockStyle.Fill;
        skDefaultLegend1.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
        skDefaultLegend1.Content = null;
        skDefaultLegend1.IsValid = false;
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
        cartesianChart.Legend = skDefaultLegend1;
        cartesianChart.Location = new Point(0, 0);
        cartesianChart.Margin = new Padding(6, 5, 6, 5);
        cartesianChart.MatchAxesScreenDataRatio = false;
        cartesianChart.Name = "cartesianChart";
        cartesianChart.Size = new Size(1594, 958);
        cartesianChart.TabIndex = 1;
        skDefaultTooltip1.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
        skDefaultTooltip1.Content = null;
        skDefaultTooltip1.IsValid = false;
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
        cartesianChart.Tooltip = skDefaultTooltip1;
        cartesianChart.TooltipFindingStrategy = LiveChartsCore.Measure.TooltipFindingStrategy.Automatic;
        cartesianChart.UpdaterThrottler = TimeSpan.Parse("00:00:00.0500000");
        // 
        // tmrRefresh
        // 
        tmrRefresh.Tick += tmrRefresh_Tick;
        // 
        // tmrAlarm
        // 
        tmrAlarm.Interval = 1000;
        tmrAlarm.Tick += tmrAlarm_Tick;
        // 
        // DashboardForm
        // 
        AutoScaleDimensions = new SizeF(13F, 28F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(12, 22, 40);
        ClientSize = new Size(2448, 1468);
        Controls.Add(panelChart);
        Controls.Add(panelRight);
        Controls.Add(panelGauges);
        Controls.Add(panelLeds);
        Controls.Add(panelHeader);
        KeyPreview = true;
        Margin = new Padding(6, 5, 6, 5);
        Name = "DashboardForm";
        Text = "大屏看板";
        Load += DashboardForm_Load;
        KeyDown += DashboardForm_KeyDown;
        panelHeader.ResumeLayout(false);
        panelHeader.PerformLayout();
        panelLeds.ResumeLayout(false);
        panelGauges.ResumeLayout(false);
        grpCount.ResumeLayout(false);
        grpCount.PerformLayout();
        grpTemp.ResumeLayout(false);
        grpPress.ResumeLayout(false);
        grpSpeed.ResumeLayout(false);
        panelRight.ResumeLayout(false);
        grpAlarm.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvAlarm).EndInit();
        panelChart.ResumeLayout(false);
        ResumeLayout(false);
    }

    private System.Windows.Forms.Label NL(string t, int x, int y) =>
        new() { Text = t, Left = x, Top = y, AutoSize = true };

    private void GaugeBox(System.Windows.Forms.Panel box, System.Windows.Forms.Label title, System.Windows.Forms.Label val, string titleText, string valText, int x, System.Drawing.Color color)
    {
        box.BackColor = System.Drawing.Color.FromArgb(25, 40, 65);
        box.Location = new System.Drawing.Point(x, 15);
        box.Size = new System.Drawing.Size(250, 170);
        title = new System.Windows.Forms.Label { Text = titleText, Left = 15, Top = 12, AutoSize = true, ForeColor = System.Drawing.Color.White, Font = new System.Drawing.Font("微软雅黑", 11F) };
        val = new System.Windows.Forms.Label { Text = valText, Left = 15, Top = 60, Width = 220, Height = 60, ForeColor = color, Font = new System.Drawing.Font("Consolas", 26F, System.Drawing.FontStyle.Bold), TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
        box.Controls.Add(title);
        box.Controls.Add(val);
        this.panelGauges.Controls.Add(box);
    }

    #endregion

    private System.Windows.Forms.Panel panelHeader;
    private System.Windows.Forms.Label lblHeader;
    private System.Windows.Forms.Label lblClock;
    private System.Windows.Forms.Button btnClose;
    private System.Windows.Forms.Panel panelLeds;
    private System.Windows.Forms.Panel ledRun;
    private System.Windows.Forms.Label lblLedRun;
    private System.Windows.Forms.Panel ledMotor;
    private System.Windows.Forms.Label lblLedMotor;
    private System.Windows.Forms.Panel ledEstop;
    private System.Windows.Forms.Label lblLedEstop;
    private System.Windows.Forms.Panel ledPlc;
    private System.Windows.Forms.Label lblLedPlc;
    private System.Windows.Forms.Panel panelGauges;
    private System.Windows.Forms.Panel grpTemp;
    private System.Windows.Forms.Label lblTempTitle;
    private System.Windows.Forms.Label lblTemp;
    private System.Windows.Forms.Panel grpPress;
    private System.Windows.Forms.Label lblPressTitle;
    private System.Windows.Forms.Label lblPress;
    private System.Windows.Forms.Panel grpSpeed;
    private System.Windows.Forms.Label lblSpeedTitle;
    private System.Windows.Forms.Label lblSpeed;
    private System.Windows.Forms.Panel grpCount;
    private System.Windows.Forms.Label lblCountTitle;
    private System.Windows.Forms.Label lblCount;
    private System.Windows.Forms.Label lblRateTitle;
    private System.Windows.Forms.Label lblRate;
    private System.Windows.Forms.ProgressBar progressBar1;
    private System.Windows.Forms.Label lblTarget;
    private System.Windows.Forms.Label lblTargetTitle;
    private System.Windows.Forms.Panel panelRight;
    private System.Windows.Forms.Panel grpAlarm;
    private System.Windows.Forms.DataGridView dgvAlarm;
    private System.Windows.Forms.DataGridViewTextBoxColumn colAlarmTime;
    private System.Windows.Forms.DataGridViewTextBoxColumn colAlarmDesc;
    private System.Windows.Forms.DataGridViewTextBoxColumn colAlarmLevel;
    private System.Windows.Forms.DataGridViewTextBoxColumn colAlarmState;
    private System.Windows.Forms.Panel panelChart;
    private LiveChartsCore.SkiaSharpView.WinForms.CartesianChart cartesianChart;
    private System.Windows.Forms.Timer tmrRefresh;
    private System.Windows.Forms.Timer tmrAlarm;
}
