namespace WinFormsAI.Forms;

partial class AlarmManageForm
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
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
        splitMain = new SplitContainer();
        grpDef = new GroupBox();
        panelDefEdit = new Panel();
        btnDefDel = new Button();
        btnDefUpdate = new Button();
        btnDefAdd = new Button();
        cmbDefStatus = new ComboBox();
        lblDefStatus = new Label();
        cmbDefLevel = new ComboBox();
        lblDefLevel = new Label();
        txtDefAddr = new TextBox();
        lblDefAddr = new Label();
        txtDefTag = new TextBox();
        lblDefTag = new Label();
        txtDefDesc = new TextBox();
        lblDefDesc = new Label();
        txtDefCode = new TextBox();
        lblDefCode = new Label();
        dgvDef = new DataGridView();
        colDefId = new DataGridViewTextBoxColumn();
        colDefCode = new DataGridViewTextBoxColumn();
        colDefDesc = new DataGridViewTextBoxColumn();
        colDefTag = new DataGridViewTextBoxColumn();
        colDefAddr = new DataGridViewTextBoxColumn();
        colDefLevel = new DataGridViewTextBoxColumn();
        colDefStatus = new DataGridViewTextBoxColumn();
        tabRight = new TabControl();
        tabActive = new TabPage();
        dgvActive = new DataGridView();
        colActId = new DataGridViewTextBoxColumn();
        colActCode = new DataGridViewTextBoxColumn();
        colActDesc = new DataGridViewTextBoxColumn();
        colActLevel = new DataGridViewTextBoxColumn();
        colActTrigger = new DataGridViewTextBoxColumn();
        colActValue = new DataGridViewTextBoxColumn();
        panelActBtns = new Panel();
        btnAckAll = new Button();
        btnAck = new Button();
        lblActiveCount = new Label();
        tabHist = new TabPage();
        dgvHist = new DataGridView();
        colHistId = new DataGridViewTextBoxColumn();
        colHistCode = new DataGridViewTextBoxColumn();
        colHistDesc = new DataGridViewTextBoxColumn();
        colHistLevel = new DataGridViewTextBoxColumn();
        colHistTrigger = new DataGridViewTextBoxColumn();
        colHistAckTime = new DataGridViewTextBoxColumn();
        colHistAckBy = new DataGridViewTextBoxColumn();
        colHistRecover = new DataGridViewTextBoxColumn();
        colHistState = new DataGridViewTextBoxColumn();
        panelHistPage = new Panel();
        lblPage = new Label();
        btnLast = new Button();
        btnNext = new Button();
        btnPrev = new Button();
        btnFirst = new Button();
        panelHistQuery = new Panel();
        btnExport = new Button();
        btnQuery = new Button();
        cmbLevel = new ComboBox();
        lblLevel = new Label();
        dtpEnd = new DateTimePicker();
        lblEnd = new Label();
        dtpStart = new DateTimePicker();
        lblStart = new Label();
        tmrRefresh = new System.Windows.Forms.Timer(components);
        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        splitMain.Panel1.SuspendLayout();
        splitMain.Panel2.SuspendLayout();
        splitMain.SuspendLayout();
        grpDef.SuspendLayout();
        panelDefEdit.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvDef).BeginInit();
        tabRight.SuspendLayout();
        tabActive.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvActive).BeginInit();
        panelActBtns.SuspendLayout();
        tabHist.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvHist).BeginInit();
        panelHistPage.SuspendLayout();
        panelHistQuery.SuspendLayout();
        SuspendLayout();
        // 
        // splitMain
        // 
        splitMain.Dock = DockStyle.Fill;
        splitMain.Location = new Point(0, 0);
        splitMain.Name = "splitMain";
        // 
        // splitMain.Panel1
        // 
        splitMain.Panel1.BackColor = Color.FromArgb(30, 35, 50);
        splitMain.Panel1.Controls.Add(grpDef);
        // 
        // splitMain.Panel2
        // 
        splitMain.Panel2.BackColor = Color.FromArgb(30, 35, 50);
        splitMain.Panel2.Controls.Add(tabRight);
        splitMain.Size = new Size(1503, 822);
        splitMain.SplitterDistance = 493;
        splitMain.SplitterWidth = 3;
        splitMain.TabIndex = 0;
        // 
        // grpDef
        // 
        grpDef.Controls.Add(panelDefEdit);
        grpDef.Controls.Add(dgvDef);
        grpDef.Dock = DockStyle.Fill;
        grpDef.Font = new Font("微软雅黑", 11F, FontStyle.Bold);
        grpDef.ForeColor = Color.LightSkyBlue;
        grpDef.Location = new Point(0, 0);
        grpDef.Name = "grpDef";
        grpDef.Size = new Size(600, 822);
        grpDef.TabIndex = 0;
        grpDef.TabStop = false;
        grpDef.Text = "报警定义";
        // 
        // panelDefEdit
        // 
        panelDefEdit.BackColor = Color.FromArgb(35, 40, 60);
        panelDefEdit.Controls.Add(btnDefDel);
        panelDefEdit.Controls.Add(btnDefUpdate);
        panelDefEdit.Controls.Add(btnDefAdd);
        panelDefEdit.Controls.Add(cmbDefStatus);
        panelDefEdit.Controls.Add(lblDefStatus);
        panelDefEdit.Controls.Add(cmbDefLevel);
        panelDefEdit.Controls.Add(lblDefLevel);
        panelDefEdit.Controls.Add(txtDefAddr);
        panelDefEdit.Controls.Add(lblDefAddr);
        panelDefEdit.Controls.Add(txtDefTag);
        panelDefEdit.Controls.Add(lblDefTag);
        panelDefEdit.Controls.Add(txtDefDesc);
        panelDefEdit.Controls.Add(lblDefDesc);
        panelDefEdit.Controls.Add(txtDefCode);
        panelDefEdit.Controls.Add(lblDefCode);
        panelDefEdit.Dock = DockStyle.Bottom;
        panelDefEdit.Location = new Point(3, 552);
        panelDefEdit.Name = "panelDefEdit";
        panelDefEdit.Size = new Size(487, 267);
        panelDefEdit.TabIndex = 0;
        // 
        // btnDefDel
        // 
        btnDefDel.BackColor = Color.FromArgb(200, 80, 80);
        btnDefDel.FlatStyle = FlatStyle.Flat;
        btnDefDel.Font = new Font("微软雅黑", 10.5F);
        btnDefDel.ForeColor = Color.White;
        btnDefDel.Location = new Point(250, 195);
        btnDefDel.Name = "btnDefDel";
        btnDefDel.Size = new Size(100, 42);
        btnDefDel.TabIndex = 14;
        btnDefDel.Text = "删除";
        btnDefDel.UseVisualStyleBackColor = false;
        btnDefDel.Click += btnDefDel_Click;
        // 
        // btnDefUpdate
        // 
        btnDefUpdate.BackColor = Color.FromArgb(60, 100, 180);
        btnDefUpdate.FlatStyle = FlatStyle.Flat;
        btnDefUpdate.Font = new Font("微软雅黑", 10.5F);
        btnDefUpdate.ForeColor = Color.White;
        btnDefUpdate.Location = new Point(130, 195);
        btnDefUpdate.Name = "btnDefUpdate";
        btnDefUpdate.Size = new Size(100, 42);
        btnDefUpdate.TabIndex = 13;
        btnDefUpdate.Text = "修改";
        btnDefUpdate.UseVisualStyleBackColor = false;
        btnDefUpdate.Click += btnDefUpdate_Click;
        // 
        // btnDefAdd
        // 
        btnDefAdd.BackColor = Color.FromArgb(50, 150, 100);
        btnDefAdd.FlatStyle = FlatStyle.Flat;
        btnDefAdd.Font = new Font("微软雅黑", 10.5F);
        btnDefAdd.ForeColor = Color.White;
        btnDefAdd.Location = new Point(15, 195);
        btnDefAdd.Name = "btnDefAdd";
        btnDefAdd.Size = new Size(100, 42);
        btnDefAdd.TabIndex = 12;
        btnDefAdd.Text = "新增";
        btnDefAdd.UseVisualStyleBackColor = false;
        btnDefAdd.Click += btnDefAdd_Click;
        // 
        // cmbDefStatus
        // 
        cmbDefStatus.BackColor = Color.FromArgb(45, 50, 70);
        cmbDefStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDefStatus.Font = new Font("微软雅黑", 10.5F);
        cmbDefStatus.ForeColor = Color.White;
        cmbDefStatus.Items.AddRange(new object[] { "禁用", "启用" });
        cmbDefStatus.Location = new Point(260, 145);
        cmbDefStatus.Name = "cmbDefStatus";
        cmbDefStatus.Size = new Size(105, 39);
        cmbDefStatus.TabIndex = 11;
        // 
        // lblDefStatus
        // 
        lblDefStatus.AutoSize = true;
        lblDefStatus.Font = new Font("微软雅黑", 10.5F);
        lblDefStatus.ForeColor = Color.LightGray;
        lblDefStatus.Location = new Point(195, 148);
        lblDefStatus.Name = "lblDefStatus";
        lblDefStatus.Size = new Size(70, 32);
        lblDefStatus.TabIndex = 10;
        lblDefStatus.Text = "状态:";
        // 
        // cmbDefLevel
        // 
        cmbDefLevel.BackColor = Color.FromArgb(45, 50, 70);
        cmbDefLevel.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDefLevel.Font = new Font("微软雅黑", 10.5F);
        cmbDefLevel.ForeColor = Color.White;
        cmbDefLevel.Items.AddRange(new object[] { "1 低", "2 中", "3 高" });
        cmbDefLevel.Location = new Point(85, 145);
        cmbDefLevel.Name = "cmbDefLevel";
        cmbDefLevel.Size = new Size(105, 39);
        cmbDefLevel.TabIndex = 9;
        // 
        // lblDefLevel
        // 
        lblDefLevel.AutoSize = true;
        lblDefLevel.Font = new Font("微软雅黑", 10.5F);
        lblDefLevel.ForeColor = Color.LightGray;
        lblDefLevel.Location = new Point(20, 148);
        lblDefLevel.Name = "lblDefLevel";
        lblDefLevel.Size = new Size(70, 32);
        lblDefLevel.TabIndex = 8;
        lblDefLevel.Text = "等级:";
        // 
        // txtDefAddr
        // 
        txtDefAddr.BackColor = Color.FromArgb(45, 50, 70);
        txtDefAddr.BorderStyle = BorderStyle.FixedSingle;
        txtDefAddr.Font = new Font("微软雅黑", 10.5F);
        txtDefAddr.ForeColor = Color.White;
        txtDefAddr.Location = new Point(260, 95);
        txtDefAddr.Name = "txtDefAddr";
        txtDefAddr.Size = new Size(155, 40);
        txtDefAddr.TabIndex = 7;
        // 
        // lblDefAddr
        // 
        lblDefAddr.AutoSize = true;
        lblDefAddr.Font = new Font("微软雅黑", 10.5F);
        lblDefAddr.ForeColor = Color.LightGray;
        lblDefAddr.Location = new Point(195, 98);
        lblDefAddr.Name = "lblDefAddr";
        lblDefAddr.Size = new Size(70, 32);
        lblDefAddr.TabIndex = 6;
        lblDefAddr.Text = "地址:";
        // 
        // txtDefTag
        // 
        txtDefTag.BackColor = Color.FromArgb(45, 50, 70);
        txtDefTag.BorderStyle = BorderStyle.FixedSingle;
        txtDefTag.Font = new Font("微软雅黑", 10.5F);
        txtDefTag.ForeColor = Color.White;
        txtDefTag.Location = new Point(85, 95);
        txtDefTag.Name = "txtDefTag";
        txtDefTag.Size = new Size(100, 40);
        txtDefTag.TabIndex = 5;
        // 
        // lblDefTag
        // 
        lblDefTag.AutoSize = true;
        lblDefTag.Font = new Font("微软雅黑", 10.5F);
        lblDefTag.ForeColor = Color.LightGray;
        lblDefTag.Location = new Point(20, 98);
        lblDefTag.Name = "lblDefTag";
        lblDefTag.Size = new Size(70, 32);
        lblDefTag.TabIndex = 4;
        lblDefTag.Text = "点位:";
        // 
        // txtDefDesc
        // 
        txtDefDesc.BackColor = Color.FromArgb(45, 50, 70);
        txtDefDesc.BorderStyle = BorderStyle.FixedSingle;
        txtDefDesc.Font = new Font("微软雅黑", 10.5F);
        txtDefDesc.ForeColor = Color.White;
        txtDefDesc.Location = new Point(260, 45);
        txtDefDesc.Name = "txtDefDesc";
        txtDefDesc.Size = new Size(155, 40);
        txtDefDesc.TabIndex = 3;
        // 
        // lblDefDesc
        // 
        lblDefDesc.AutoSize = true;
        lblDefDesc.Font = new Font("微软雅黑", 10.5F);
        lblDefDesc.ForeColor = Color.LightGray;
        lblDefDesc.Location = new Point(195, 48);
        lblDefDesc.Name = "lblDefDesc";
        lblDefDesc.Size = new Size(70, 32);
        lblDefDesc.TabIndex = 2;
        lblDefDesc.Text = "描述:";
        // 
        // txtDefCode
        // 
        txtDefCode.BackColor = Color.FromArgb(45, 50, 70);
        txtDefCode.BorderStyle = BorderStyle.FixedSingle;
        txtDefCode.Font = new Font("微软雅黑", 10.5F);
        txtDefCode.ForeColor = Color.White;
        txtDefCode.Location = new Point(85, 45);
        txtDefCode.Name = "txtDefCode";
        txtDefCode.Size = new Size(100, 40);
        txtDefCode.TabIndex = 1;
        // 
        // lblDefCode
        // 
        lblDefCode.AutoSize = true;
        lblDefCode.Font = new Font("微软雅黑", 10.5F);
        lblDefCode.ForeColor = Color.LightGray;
        lblDefCode.Location = new Point(20, 48);
        lblDefCode.Name = "lblDefCode";
        lblDefCode.Size = new Size(70, 32);
        lblDefCode.TabIndex = 0;
        lblDefCode.Text = "编码:";
        // 
        // dgvDef
        // 
        dgvDef.AllowUserToAddRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(35, 40, 60);
        dgvDef.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        dgvDef.BackgroundColor = Color.FromArgb(40, 45, 65);
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(50, 60, 90);
        dataGridViewCellStyle2.Font = new Font("微软雅黑", 11F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = Color.LightSkyBlue;
        dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        dgvDef.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        dgvDef.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvDef.Columns.AddRange(new DataGridViewColumn[] { colDefId, colDefCode, colDefDesc, colDefTag, colDefAddr, colDefLevel, colDefStatus });
        dgvDef.Dock = DockStyle.Top;
        dgvDef.Location = new Point(3, 37);
        dgvDef.Name = "dgvDef";
        dgvDef.ReadOnly = true;
        dgvDef.RowHeadersWidth = 50;
        dgvDef.RowTemplate.DefaultCellStyle.BackColor = Color.FromArgb(40, 45, 65);
        dgvDef.RowTemplate.DefaultCellStyle.ForeColor = Color.White;
        dgvDef.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvDef.Size = new Size(487, 425);
        dgvDef.TabIndex = 1;
        dgvDef.SelectionChanged += dgvDef_SelectionChanged;
        // 
        // colDefId
        // 
        colDefId.DataPropertyName = "Id";
        colDefId.HeaderText = "ID";
        colDefId.MinimumWidth = 9;
        colDefId.Name = "colDefId";
        colDefId.ReadOnly = true;
        colDefId.Width = 50;
        // 
        // colDefCode
        // 
        colDefCode.DataPropertyName = "AlarmCode";
        colDefCode.HeaderText = "报警编码";
        colDefCode.MinimumWidth = 9;
        colDefCode.Name = "colDefCode";
        colDefCode.ReadOnly = true;
        colDefCode.Width = 200;
        // 
        // colDefDesc
        // 
        colDefDesc.DataPropertyName = "AlarmDesc";
        colDefDesc.HeaderText = "描述";
        colDefDesc.MinimumWidth = 9;
        colDefDesc.Name = "colDefDesc";
        colDefDesc.ReadOnly = true;
        colDefDesc.Width = 300;
        // 
        // colDefTag
        // 
        colDefTag.DataPropertyName = "TagCode";
        colDefTag.HeaderText = "点位";
        colDefTag.MinimumWidth = 9;
        colDefTag.Name = "colDefTag";
        colDefTag.ReadOnly = true;
        colDefTag.Width = 130;
        // 
        // colDefAddr
        // 
        colDefAddr.DataPropertyName = "Address";
        colDefAddr.HeaderText = "PLC地址";
        colDefAddr.MinimumWidth = 9;
        colDefAddr.Name = "colDefAddr";
        colDefAddr.ReadOnly = true;
        colDefAddr.Width = 150;
        // 
        // colDefLevel
        // 
        colDefLevel.DataPropertyName = "Level";
        colDefLevel.HeaderText = "等级";
        colDefLevel.MinimumWidth = 9;
        colDefLevel.Name = "colDefLevel";
        colDefLevel.ReadOnly = true;
        colDefLevel.Width = 50;
        // 
        // colDefStatus
        // 
        colDefStatus.DataPropertyName = "Status";
        colDefStatus.HeaderText = "状态";
        colDefStatus.MinimumWidth = 9;
        colDefStatus.Name = "colDefStatus";
        colDefStatus.ReadOnly = true;
        colDefStatus.Width = 50;
        // 
        // tabRight
        // 
        tabRight.Controls.Add(tabActive);
        tabRight.Controls.Add(tabHist);
        tabRight.Dock = DockStyle.Fill;
        tabRight.Font = new Font("微软雅黑", 10F);
        tabRight.ForeColor = Color.LightSkyBlue;
        tabRight.Location = new Point(0, 0);
        tabRight.Name = "tabRight";
        tabRight.SelectedIndex = 0;
        tabRight.Size = new Size(1007, 822);
        tabRight.TabIndex = 0;
        // 
        // tabActive
        // 
        tabActive.BackColor = Color.FromArgb(35, 40, 60);
        tabActive.Controls.Add(dgvActive);
        tabActive.Controls.Add(panelActBtns);
        tabActive.Location = new Point(4, 39);
        tabActive.Name = "tabActive";
        tabActive.Padding = new Padding(5);
        tabActive.Size = new Size(999, 779);
        tabActive.TabIndex = 0;
        tabActive.Text = "实时报警";
        // 
        // dgvActive
        // 
        dgvActive.AllowUserToAddRows = false;
        dataGridViewCellStyle3.BackColor = Color.FromArgb(35, 40, 60);
        dgvActive.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
        dgvActive.BackgroundColor = Color.FromArgb(40, 45, 65);
        dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle4.BackColor = Color.FromArgb(50, 60, 90);
        dataGridViewCellStyle4.Font = new Font("微软雅黑", 10F);
        dataGridViewCellStyle4.ForeColor = Color.LightSkyBlue;
        dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
        dgvActive.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
        dgvActive.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvActive.Columns.AddRange(new DataGridViewColumn[] { colActId, colActCode, colActDesc, colActLevel, colActTrigger, colActValue });
        dgvActive.Dock = DockStyle.Fill;
        dgvActive.Location = new Point(5, 45);
        dgvActive.Name = "dgvActive";
        dgvActive.ReadOnly = true;
        dgvActive.RowHeadersWidth = 50;
        dgvActive.RowTemplate.DefaultCellStyle.BackColor = Color.FromArgb(40, 45, 65);
        dgvActive.RowTemplate.DefaultCellStyle.ForeColor = Color.White;
        dgvActive.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvActive.Size = new Size(989, 729);
        dgvActive.TabIndex = 0;
        // 
        // colActId
        // 
        colActId.DataPropertyName = "Id";
        colActId.HeaderText = "ID";
        colActId.MinimumWidth = 9;
        colActId.Name = "colActId";
        colActId.ReadOnly = true;
        colActId.Width = 175;
        // 
        // colActCode
        // 
        colActCode.DataPropertyName = "AlarmCode";
        colActCode.HeaderText = "报警编码";
        colActCode.MinimumWidth = 9;
        colActCode.Name = "colActCode";
        colActCode.ReadOnly = true;
        colActCode.Width = 200;
        // 
        // colActDesc
        // 
        colActDesc.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colActDesc.DataPropertyName = "AlarmDesc";
        colActDesc.HeaderText = "描述";
        colActDesc.MinimumWidth = 9;
        colActDesc.Name = "colActDesc";
        colActDesc.ReadOnly = true;
        // 
        // colActLevel
        // 
        colActLevel.DataPropertyName = "Level";
        colActLevel.HeaderText = "等级";
        colActLevel.MinimumWidth = 9;
        colActLevel.Name = "colActLevel";
        colActLevel.ReadOnly = true;
        colActLevel.Width = 175;
        // 
        // colActTrigger
        // 
        colActTrigger.DataPropertyName = "TriggerTime";
        colActTrigger.HeaderText = "触发时间";
        colActTrigger.MinimumWidth = 9;
        colActTrigger.Name = "colActTrigger";
        colActTrigger.ReadOnly = true;
        colActTrigger.Width = 230;
        // 
        // colActValue
        // 
        colActValue.DataPropertyName = "CurrentValue";
        colActValue.HeaderText = "当前值";
        colActValue.MinimumWidth = 9;
        colActValue.Name = "colActValue";
        colActValue.ReadOnly = true;
        colActValue.Width = 175;
        // 
        // panelActBtns
        // 
        panelActBtns.BackColor = Color.FromArgb(40, 45, 65);
        panelActBtns.Controls.Add(btnAckAll);
        panelActBtns.Controls.Add(btnAck);
        panelActBtns.Controls.Add(lblActiveCount);
        panelActBtns.Dock = DockStyle.Top;
        panelActBtns.Location = new Point(5, 5);
        panelActBtns.Name = "panelActBtns";
        panelActBtns.Size = new Size(989, 40);
        panelActBtns.TabIndex = 1;
        // 
        // btnAckAll
        // 
        btnAckAll.BackColor = Color.FromArgb(60, 100, 180);
        btnAckAll.FlatStyle = FlatStyle.Flat;
        btnAckAll.Font = new Font("微软雅黑", 9F);
        btnAckAll.ForeColor = Color.White;
        btnAckAll.Location = new Point(636, 2);
        btnAckAll.Name = "btnAckAll";
        btnAckAll.Size = new Size(137, 35);
        btnAckAll.TabIndex = 2;
        btnAckAll.Text = "全部确认";
        btnAckAll.UseVisualStyleBackColor = false;
        btnAckAll.Click += btnAckAll_Click;
        // 
        // btnAck
        // 
        btnAck.BackColor = Color.FromArgb(60, 100, 180);
        btnAck.FlatStyle = FlatStyle.Flat;
        btnAck.Font = new Font("微软雅黑", 9F);
        btnAck.ForeColor = Color.White;
        btnAck.Location = new Point(489, 2);
        btnAck.Name = "btnAck";
        btnAck.Size = new Size(130, 35);
        btnAck.TabIndex = 1;
        btnAck.Text = "确认选中";
        btnAck.UseVisualStyleBackColor = false;
        btnAck.Click += btnAck_Click;
        // 
        // lblActiveCount
        // 
        lblActiveCount.AutoSize = true;
        lblActiveCount.Font = new Font("微软雅黑", 10F);
        lblActiveCount.ForeColor = Color.LightGray;
        lblActiveCount.Location = new Point(10, 10);
        lblActiveCount.Name = "lblActiveCount";
        lblActiveCount.Size = new Size(203, 31);
        lblActiveCount.TabIndex = 0;
        lblActiveCount.Text = "未确认报警：0 条";
        // 
        // tabHist
        // 
        tabHist.BackColor = Color.FromArgb(35, 40, 60);
        tabHist.Controls.Add(dgvHist);
        tabHist.Controls.Add(panelHistPage);
        tabHist.Controls.Add(panelHistQuery);
        tabHist.Location = new Point(4, 39);
        tabHist.Name = "tabHist";
        tabHist.Padding = new Padding(5);
        tabHist.Size = new Size(999, 779);
        tabHist.TabIndex = 1;
        tabHist.Text = "历史报警";
        // 
        // dgvHist
        // 
        dgvHist.AllowUserToAddRows = false;
        dataGridViewCellStyle5.BackColor = Color.FromArgb(35, 40, 60);
        dgvHist.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
        dgvHist.BackgroundColor = Color.FromArgb(40, 45, 65);
        dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle6.BackColor = Color.FromArgb(50, 60, 90);
        dataGridViewCellStyle6.Font = new Font("微软雅黑", 10F);
        dataGridViewCellStyle6.ForeColor = Color.LightSkyBlue;
        dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
        dgvHist.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
        dgvHist.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvHist.Columns.AddRange(new DataGridViewColumn[] { colHistId, colHistCode, colHistDesc, colHistLevel, colHistTrigger, colHistAckTime, colHistAckBy, colHistRecover, colHistState });
        dgvHist.Dock = DockStyle.Fill;
        dgvHist.Location = new Point(5, 50);
        dgvHist.Name = "dgvHist";
        dgvHist.ReadOnly = true;
        dgvHist.RowHeadersWidth = 50;
        dgvHist.RowTemplate.DefaultCellStyle.BackColor = Color.FromArgb(40, 45, 65);
        dgvHist.RowTemplate.DefaultCellStyle.ForeColor = Color.White;
        dgvHist.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvHist.Size = new Size(989, 689);
        dgvHist.TabIndex = 0;
        // 
        // colHistId
        // 
        colHistId.DataPropertyName = "Id";
        colHistId.HeaderText = "ID";
        colHistId.MinimumWidth = 9;
        colHistId.Name = "colHistId";
        colHistId.ReadOnly = true;
        colHistId.Width = 175;
        // 
        // colHistCode
        // 
        colHistCode.DataPropertyName = "AlarmCode";
        colHistCode.HeaderText = "报警编码";
        colHistCode.MinimumWidth = 9;
        colHistCode.Name = "colHistCode";
        colHistCode.ReadOnly = true;
        colHistCode.Width = 200;
        // 
        // colHistDesc
        // 
        colHistDesc.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colHistDesc.DataPropertyName = "AlarmDesc";
        colHistDesc.HeaderText = "描述";
        colHistDesc.MinimumWidth = 9;
        colHistDesc.Name = "colHistDesc";
        colHistDesc.ReadOnly = true;
        // 
        // colHistLevel
        // 
        colHistLevel.DataPropertyName = "Level";
        colHistLevel.HeaderText = "等级";
        colHistLevel.MinimumWidth = 9;
        colHistLevel.Name = "colHistLevel";
        colHistLevel.ReadOnly = true;
        colHistLevel.Width = 60;
        // 
        // colHistTrigger
        // 
        colHistTrigger.DataPropertyName = "TriggerTime";
        colHistTrigger.HeaderText = "触发时间";
        colHistTrigger.MinimumWidth = 9;
        colHistTrigger.Name = "colHistTrigger";
        colHistTrigger.ReadOnly = true;
        colHistTrigger.Width = 230;
        // 
        // colHistAckTime
        // 
        colHistAckTime.DataPropertyName = "AckTime";
        colHistAckTime.HeaderText = "确认时间";
        colHistAckTime.MinimumWidth = 9;
        colHistAckTime.Name = "colHistAckTime";
        colHistAckTime.ReadOnly = true;
        colHistAckTime.Width = 230;
        // 
        // colHistAckBy
        // 
        colHistAckBy.DataPropertyName = "AckBy";
        colHistAckBy.HeaderText = "确认人";
        colHistAckBy.MinimumWidth = 9;
        colHistAckBy.Name = "colHistAckBy";
        colHistAckBy.ReadOnly = true;
        colHistAckBy.Width = 200;
        // 
        // colHistRecover
        // 
        colHistRecover.DataPropertyName = "RecoverTime";
        colHistRecover.HeaderText = "恢复时间";
        colHistRecover.MinimumWidth = 9;
        colHistRecover.Name = "colHistRecover";
        colHistRecover.ReadOnly = true;
        colHistRecover.Width = 230;
        // 
        // colHistState
        // 
        colHistState.DataPropertyName = "State";
        colHistState.HeaderText = "状态";
        colHistState.MinimumWidth = 9;
        colHistState.Name = "colHistState";
        colHistState.ReadOnly = true;
        colHistState.Width = 60;
        // 
        // panelHistPage
        // 
        panelHistPage.BackColor = Color.FromArgb(40, 45, 65);
        panelHistPage.Controls.Add(lblPage);
        panelHistPage.Controls.Add(btnLast);
        panelHistPage.Controls.Add(btnNext);
        panelHistPage.Controls.Add(btnPrev);
        panelHistPage.Controls.Add(btnFirst);
        panelHistPage.Dock = DockStyle.Bottom;
        panelHistPage.Location = new Point(5, 739);
        panelHistPage.Name = "panelHistPage";
        panelHistPage.Size = new Size(989, 35);
        panelHistPage.TabIndex = 2;
        // 
        // lblPage
        // 
        lblPage.AutoSize = true;
        lblPage.Font = new Font("微软雅黑", 10F);
        lblPage.ForeColor = Color.LightGray;
        lblPage.Location = new Point(350, 7);
        lblPage.Name = "lblPage";
        lblPage.Size = new Size(90, 31);
        lblPage.TabIndex = 4;
        lblPage.Text = "第 1 页";
        // 
        // btnLast
        // 
        btnLast.BackColor = Color.FromArgb(50, 60, 90);
        btnLast.FlatStyle = FlatStyle.Flat;
        btnLast.Font = new Font("微软雅黑", 9F);
        btnLast.ForeColor = Color.White;
        btnLast.Location = new Point(250, 5);
        btnLast.Name = "btnLast";
        btnLast.Size = new Size(70, 28);
        btnLast.TabIndex = 3;
        btnLast.Text = "末页";
        btnLast.UseVisualStyleBackColor = false;
        btnLast.Click += btnLast_Click;
        // 
        // btnNext
        // 
        btnNext.BackColor = Color.FromArgb(50, 60, 90);
        btnNext.FlatStyle = FlatStyle.Flat;
        btnNext.Font = new Font("微软雅黑", 9F);
        btnNext.ForeColor = Color.White;
        btnNext.Location = new Point(170, 5);
        btnNext.Name = "btnNext";
        btnNext.Size = new Size(70, 28);
        btnNext.TabIndex = 2;
        btnNext.Text = "下一页";
        btnNext.UseVisualStyleBackColor = false;
        btnNext.Click += btnNext_Click;
        // 
        // btnPrev
        // 
        btnPrev.BackColor = Color.FromArgb(50, 60, 90);
        btnPrev.FlatStyle = FlatStyle.Flat;
        btnPrev.Font = new Font("微软雅黑", 9F);
        btnPrev.ForeColor = Color.White;
        btnPrev.Location = new Point(90, 5);
        btnPrev.Name = "btnPrev";
        btnPrev.Size = new Size(70, 28);
        btnPrev.TabIndex = 1;
        btnPrev.Text = "上一页";
        btnPrev.UseVisualStyleBackColor = false;
        btnPrev.Click += btnPrev_Click;
        // 
        // btnFirst
        // 
        btnFirst.BackColor = Color.FromArgb(50, 60, 90);
        btnFirst.FlatStyle = FlatStyle.Flat;
        btnFirst.Font = new Font("微软雅黑", 9F);
        btnFirst.ForeColor = Color.White;
        btnFirst.Location = new Point(15, 5);
        btnFirst.Name = "btnFirst";
        btnFirst.Size = new Size(65, 28);
        btnFirst.TabIndex = 0;
        btnFirst.Text = "首页";
        btnFirst.UseVisualStyleBackColor = false;
        btnFirst.Click += btnFirst_Click;
        // 
        // panelHistQuery
        // 
        panelHistQuery.BackColor = Color.FromArgb(40, 45, 65);
        panelHistQuery.Controls.Add(btnExport);
        panelHistQuery.Controls.Add(btnQuery);
        panelHistQuery.Controls.Add(cmbLevel);
        panelHistQuery.Controls.Add(lblLevel);
        panelHistQuery.Controls.Add(dtpEnd);
        panelHistQuery.Controls.Add(lblEnd);
        panelHistQuery.Controls.Add(dtpStart);
        panelHistQuery.Controls.Add(lblStart);
        panelHistQuery.Dock = DockStyle.Top;
        panelHistQuery.Location = new Point(5, 5);
        panelHistQuery.Name = "panelHistQuery";
        panelHistQuery.Size = new Size(989, 45);
        panelHistQuery.TabIndex = 1;
        // 
        // btnExport
        // 
        btnExport.BackColor = Color.FromArgb(50, 150, 100);
        btnExport.FlatStyle = FlatStyle.Flat;
        btnExport.Font = new Font("微软雅黑", 9F);
        btnExport.ForeColor = Color.White;
        btnExport.Location = new Point(850, 7);
        btnExport.Name = "btnExport";
        btnExport.Size = new Size(106, 37);
        btnExport.TabIndex = 7;
        btnExport.Text = "导出 CSV";
        btnExport.UseVisualStyleBackColor = false;
        btnExport.Click += btnExport_Click;
        // 
        // btnQuery
        // 
        btnQuery.BackColor = Color.FromArgb(60, 100, 180);
        btnQuery.FlatStyle = FlatStyle.Flat;
        btnQuery.Font = new Font("微软雅黑", 9F);
        btnQuery.ForeColor = Color.White;
        btnQuery.Location = new Point(748, 8);
        btnQuery.Name = "btnQuery";
        btnQuery.Size = new Size(96, 36);
        btnQuery.TabIndex = 6;
        btnQuery.Text = "查询";
        btnQuery.UseVisualStyleBackColor = false;
        btnQuery.Click += btnQuery_Click;
        // 
        // cmbLevel
        // 
        cmbLevel.BackColor = Color.FromArgb(45, 50, 70);
        cmbLevel.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbLevel.Font = new Font("微软雅黑", 9F);
        cmbLevel.ForeColor = Color.White;
        cmbLevel.Items.AddRange(new object[] { "全部", "1 低", "2 中", "3 高" });
        cmbLevel.Location = new Point(621, 10);
        cmbLevel.Name = "cmbLevel";
        cmbLevel.Size = new Size(90, 36);
        cmbLevel.TabIndex = 5;
        // 
        // lblLevel
        // 
        lblLevel.AutoSize = true;
        lblLevel.Font = new Font("微软雅黑", 10F);
        lblLevel.ForeColor = Color.LightGray;
        lblLevel.Location = new Point(547, 14);
        lblLevel.Name = "lblLevel";
        lblLevel.Size = new Size(68, 31);
        lblLevel.TabIndex = 4;
        lblLevel.Text = "等级:";
        // 
        // dtpEnd
        // 
        dtpEnd.BackColor = Color.FromArgb(45, 50, 70);
        dtpEnd.CustomFormat = "yyyy-MM-dd HH:mm:ss";
        dtpEnd.Font = new Font("微软雅黑", 9F);
        dtpEnd.ForeColor = Color.White;
        dtpEnd.Format = DateTimePickerFormat.Custom;
        dtpEnd.Location = new Point(381, 10);
        dtpEnd.Name = "dtpEnd";
        dtpEnd.Size = new Size(160, 35);
        dtpEnd.TabIndex = 3;
        // 
        // lblEnd
        // 
        lblEnd.AutoSize = true;
        lblEnd.Font = new Font("微软雅黑", 10F);
        lblEnd.ForeColor = Color.LightGray;
        lblEnd.Location = new Point(305, 13);
        lblEnd.Name = "lblEnd";
        lblEnd.Size = new Size(68, 31);
        lblEnd.TabIndex = 2;
        lblEnd.Text = "结束:";
        // 
        // dtpStart
        // 
        dtpStart.BackColor = Color.FromArgb(45, 50, 70);
        dtpStart.CustomFormat = "yyyy-MM-dd HH:mm:ss";
        dtpStart.Font = new Font("微软雅黑", 9F);
        dtpStart.ForeColor = Color.White;
        dtpStart.Format = DateTimePickerFormat.Custom;
        dtpStart.Location = new Point(125, 8);
        dtpStart.Name = "dtpStart";
        dtpStart.Size = new Size(160, 35);
        dtpStart.TabIndex = 1;
        // 
        // lblStart
        // 
        lblStart.AutoSize = true;
        lblStart.Font = new Font("微软雅黑", 10F);
        lblStart.ForeColor = Color.LightGray;
        lblStart.Location = new Point(3, 10);
        lblStart.Name = "lblStart";
        lblStart.Size = new Size(116, 31);
        lblStart.TabIndex = 0;
        lblStart.Text = "起始时间:";
        // 
        // tmrRefresh
        // 
        tmrRefresh.Interval = 3000;
        // 
        // AlarmManageForm
        // 
        AutoScaleDimensions = new SizeF(13F, 28F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(30, 35, 50);
        ClientSize = new Size(1503, 822);
        Controls.Add(splitMain);
        Name = "AlarmManageForm";
        Text = "报警管理";
        Load += AlarmManageForm_Load;
        splitMain.Panel1.ResumeLayout(false);
        splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        splitMain.ResumeLayout(false);
        grpDef.ResumeLayout(false);
        panelDefEdit.ResumeLayout(false);
        panelDefEdit.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvDef).EndInit();
        tabRight.ResumeLayout(false);
        tabActive.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvActive).EndInit();
        panelActBtns.ResumeLayout(false);
        panelActBtns.PerformLayout();
        tabHist.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvHist).EndInit();
        panelHistPage.ResumeLayout(false);
        panelHistPage.PerformLayout();
        panelHistQuery.ResumeLayout(false);
        panelHistQuery.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.SplitContainer splitMain;
    private System.Windows.Forms.GroupBox grpDef;
    private System.Windows.Forms.DataGridView dgvDef;
    private System.Windows.Forms.DataGridViewTextBoxColumn colDefId;
    private System.Windows.Forms.DataGridViewTextBoxColumn colDefCode;
    private System.Windows.Forms.DataGridViewTextBoxColumn colDefDesc;
    private System.Windows.Forms.DataGridViewTextBoxColumn colDefTag;
    private System.Windows.Forms.DataGridViewTextBoxColumn colDefAddr;
    private System.Windows.Forms.DataGridViewTextBoxColumn colDefLevel;
    private System.Windows.Forms.DataGridViewTextBoxColumn colDefStatus;
    private System.Windows.Forms.Panel panelDefEdit;
    private System.Windows.Forms.Label lblDefCode;
    private System.Windows.Forms.TextBox txtDefCode;
    private System.Windows.Forms.Label lblDefDesc;
    private System.Windows.Forms.TextBox txtDefDesc;
    private System.Windows.Forms.Label lblDefTag;
    private System.Windows.Forms.TextBox txtDefTag;
    private System.Windows.Forms.Label lblDefAddr;
    private System.Windows.Forms.TextBox txtDefAddr;
    private System.Windows.Forms.Label lblDefLevel;
    private System.Windows.Forms.ComboBox cmbDefLevel;
    private System.Windows.Forms.Label lblDefStatus;
    private System.Windows.Forms.ComboBox cmbDefStatus;
    private System.Windows.Forms.Button btnDefAdd;
    private System.Windows.Forms.Button btnDefUpdate;
    private System.Windows.Forms.Button btnDefDel;
    private System.Windows.Forms.TabControl tabRight;
    private System.Windows.Forms.TabPage tabActive;
    private System.Windows.Forms.DataGridView dgvActive;
    private System.Windows.Forms.DataGridViewTextBoxColumn colActId;
    private System.Windows.Forms.DataGridViewTextBoxColumn colActCode;
    private System.Windows.Forms.DataGridViewTextBoxColumn colActDesc;
    private System.Windows.Forms.DataGridViewTextBoxColumn colActLevel;
    private System.Windows.Forms.DataGridViewTextBoxColumn colActTrigger;
    private System.Windows.Forms.DataGridViewTextBoxColumn colActValue;
    private System.Windows.Forms.Panel panelActBtns;
    private System.Windows.Forms.Label lblActiveCount;
    private System.Windows.Forms.Button btnAck;
    private System.Windows.Forms.Button btnAckAll;
    private System.Windows.Forms.TabPage tabHist;
    private System.Windows.Forms.Panel panelHistQuery;
    private System.Windows.Forms.Label lblStart;
    private System.Windows.Forms.DateTimePicker dtpStart;
    private System.Windows.Forms.Label lblEnd;
    private System.Windows.Forms.DateTimePicker dtpEnd;
    private System.Windows.Forms.Label lblLevel;
    private System.Windows.Forms.ComboBox cmbLevel;
    private System.Windows.Forms.Button btnQuery;
    private System.Windows.Forms.Button btnExport;
    private System.Windows.Forms.DataGridView dgvHist;
    private System.Windows.Forms.DataGridViewTextBoxColumn colHistId;
    private System.Windows.Forms.DataGridViewTextBoxColumn colHistCode;
    private System.Windows.Forms.DataGridViewTextBoxColumn colHistDesc;
    private System.Windows.Forms.DataGridViewTextBoxColumn colHistLevel;
    private System.Windows.Forms.DataGridViewTextBoxColumn colHistTrigger;
    private System.Windows.Forms.DataGridViewTextBoxColumn colHistAckTime;
    private System.Windows.Forms.DataGridViewTextBoxColumn colHistAckBy;
    private System.Windows.Forms.DataGridViewTextBoxColumn colHistRecover;
    private System.Windows.Forms.DataGridViewTextBoxColumn colHistState;
    private System.Windows.Forms.Panel panelHistPage;
    private System.Windows.Forms.Button btnFirst;
    private System.Windows.Forms.Button btnPrev;
    private System.Windows.Forms.Button btnNext;
    private System.Windows.Forms.Button btnLast;
    private System.Windows.Forms.Label lblPage;
    private System.Windows.Forms.Timer tmrRefresh;
}