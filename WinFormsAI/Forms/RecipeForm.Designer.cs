namespace WinFormsAI.Forms;

partial class RecipeForm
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
        this.splitContainer1 = new System.Windows.Forms.SplitContainer();
        this.dgvRecipe = new System.Windows.Forms.DataGridView();
        this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colDb = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colStart = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.grpMain = new System.Windows.Forms.GroupBox();
        this.btnExport = new System.Windows.Forms.Button();
        this.btnImport = new System.Windows.Forms.Button();
        this.btnDownload = new System.Windows.Forms.Button();
        this.btnDelete = new System.Windows.Forms.Button();
        this.btnUpdate = new System.Windows.Forms.Button();
        this.btnAdd = new System.Windows.Forms.Button();
        this.numStartByte = new System.Windows.Forms.NumericUpDown();
        this.lblStartByte = new System.Windows.Forms.Label();
        this.numDbBlock = new System.Windows.Forms.NumericUpDown();
        this.lblDbBlock = new System.Windows.Forms.Label();
        this.txtVersion = new System.Windows.Forms.TextBox();
        this.lblVersion = new System.Windows.Forms.Label();
        this.txtProductType = new System.Windows.Forms.TextBox();
        this.lblProductType = new System.Windows.Forms.Label();
        this.txtRecipeName = new System.Windows.Forms.TextBox();
        this.lblRecipeName = new System.Windows.Forms.Label();
        this.txtRecipeCode = new System.Windows.Forms.TextBox();
        this.lblRecipeCode = new System.Windows.Forms.Label();
        this.grpItems = new System.Windows.Forms.GroupBox();
        this.panelItemBtns = new System.Windows.Forms.Panel();
        this.btnItemDel = new System.Windows.Forms.Button();
        this.btnItemEdit = new System.Windows.Forms.Button();
        this.btnItemAdd = new System.Windows.Forms.Button();
        this.dgvItems = new System.Windows.Forms.DataGridView();
        this.colItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colItemCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colItemType = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colItemOffset = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colItemValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colItemUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
        ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
        this.splitContainer1.Panel1.SuspendLayout();
        this.splitContainer1.Panel2.SuspendLayout();
        this.splitContainer1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvRecipe)).BeginInit();
        this.grpMain.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numStartByte)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numDbBlock)).BeginInit();
        this.grpItems.SuspendLayout();
        this.panelItemBtns.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
        this.SuspendLayout();
        // 
        // splitContainer1
        // 
        this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
        this.splitContainer1.Location = new System.Drawing.Point(0, 0);
        this.splitContainer1.Name = "splitContainer1";
        // 
        // splitContainer1.Panel1
        // 
        this.splitContainer1.Panel1.BackColor = System.Drawing.Color.FromArgb(30, 35, 50);
        this.splitContainer1.Panel1.Controls.Add(this.dgvRecipe);
        // 
        // splitContainer1.Panel2
        // 
        this.splitContainer1.Panel2.BackColor = System.Drawing.Color.FromArgb(30, 35, 50);
        this.splitContainer1.Panel2.Controls.Add(this.grpItems);
        this.splitContainer1.Panel2.Controls.Add(this.grpMain);
        this.splitContainer1.Size = new System.Drawing.Size(1280, 720);
        this.splitContainer1.SplitterDistance = 400;
        this.splitContainer1.SplitterWidth = 3;
        this.splitContainer1.TabIndex = 0;
        // 
        // dgvRecipe
        // 
        this.dgvRecipe.AllowUserToAddRows = false;
        this.dgvRecipe.BackgroundColor = System.Drawing.Color.FromArgb(40, 45, 65);
        this.dgvRecipe.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(50, 60, 90);
        this.dgvRecipe.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.LightSkyBlue;
        this.dgvRecipe.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvRecipe.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colCode,
            this.colName,
            this.colDb,
            this.colStart,
            this.colStatus});
        this.dgvRecipe.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvRecipe.Location = new System.Drawing.Point(0, 0);
        this.dgvRecipe.Name = "dgvRecipe";
        this.dgvRecipe.ReadOnly = true;
        this.dgvRecipe.RowHeadersVisible = false;
        this.dgvRecipe.RowTemplate.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(40, 45, 65);
        this.dgvRecipe.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.White;
        this.dgvRecipe.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvRecipe.Size = new System.Drawing.Size(400, 720);
        this.dgvRecipe.TabIndex = 0;
        this.dgvRecipe.SelectionChanged += new System.EventHandler(this.dgvRecipe_SelectionChanged);
        // 
        // colId
        // 
        this.colId.DataPropertyName = "Id";
        this.colId.HeaderText = "ID";
        this.colId.Width = 50;
        // 
        // colCode
        // 
        this.colCode.DataPropertyName = "RecipeCode";
        this.colCode.HeaderText = "配方编码";
        this.colCode.Width = 120;
        // 
        // colName
        // 
        this.colName.DataPropertyName = "RecipeName";
        this.colName.HeaderText = "配方名称";
        this.colName.Width = 130;
        // 
        // colDb
        // 
        this.colDb.DataPropertyName = "DbBlock";
        this.colDb.HeaderText = "DB块";
        this.colDb.Width = 60;
        // 
        // colStart
        // 
        this.colStart.DataPropertyName = "StartByte";
        this.colStart.HeaderText = "起始";
        this.colStart.Width = 60;
        // 
        // colStatus
        // 
        this.colStatus.DataPropertyName = "Status";
        this.colStatus.HeaderText = "状态";
        this.colStatus.Width = 60;
        // 
        // grpMain
        // 
        this.grpMain.BackColor = System.Drawing.Color.FromArgb(35, 40, 60);
        this.grpMain.Controls.Add(this.btnExport);
        this.grpMain.Controls.Add(this.btnImport);
        this.grpMain.Controls.Add(this.btnDownload);
        this.grpMain.Controls.Add(this.btnDelete);
        this.grpMain.Controls.Add(this.btnUpdate);
        this.grpMain.Controls.Add(this.btnAdd);
        this.grpMain.Controls.Add(this.numStartByte);
        this.grpMain.Controls.Add(this.lblStartByte);
        this.grpMain.Controls.Add(this.numDbBlock);
        this.grpMain.Controls.Add(this.lblDbBlock);
        this.grpMain.Controls.Add(this.txtVersion);
        this.grpMain.Controls.Add(this.lblVersion);
        this.grpMain.Controls.Add(this.txtProductType);
        this.grpMain.Controls.Add(this.lblProductType);
        this.grpMain.Controls.Add(this.txtRecipeName);
        this.grpMain.Controls.Add(this.lblRecipeName);
        this.grpMain.Controls.Add(this.txtRecipeCode);
        this.grpMain.Controls.Add(this.lblRecipeCode);
        this.grpMain.Dock = System.Windows.Forms.DockStyle.Top;
        this.grpMain.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
        this.grpMain.ForeColor = System.Drawing.Color.LightSkyBlue;
        this.grpMain.Location = new System.Drawing.Point(0, 0);
        this.grpMain.Name = "grpMain";
        this.grpMain.Size = new System.Drawing.Size(877, 220);
        this.grpMain.TabIndex = 0;
        this.grpMain.TabStop = false;
        this.grpMain.Text = "配方信息";
        // 
        // btnExport
        // 
        this.btnExport.BackColor = System.Drawing.Color.FromArgb(60, 100, 180);
        this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnExport.Font = new System.Drawing.Font("微软雅黑", 10.5F);
        this.btnExport.ForeColor = System.Drawing.Color.White;
        this.btnExport.Location = new System.Drawing.Point(590, 135);
        this.btnExport.Name = "btnExport";
        this.btnExport.Size = new System.Drawing.Size(100, 34);
        this.btnExport.TabIndex = 16;
        this.btnExport.Text = "导出Excel";
        this.btnExport.UseVisualStyleBackColor = false;
        this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
        // 
        // btnImport
        // 
        this.btnImport.BackColor = System.Drawing.Color.FromArgb(60, 100, 180);
        this.btnImport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnImport.Font = new System.Drawing.Font("微软雅黑", 10.5F);
        this.btnImport.ForeColor = System.Drawing.Color.White;
        this.btnImport.Location = new System.Drawing.Point(470, 135);
        this.btnImport.Name = "btnImport";
        this.btnImport.Size = new System.Drawing.Size(100, 34);
        this.btnImport.TabIndex = 15;
        this.btnImport.Text = "导入Excel";
        this.btnImport.UseVisualStyleBackColor = false;
        this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
        // 
        // btnDownload
        // 
        this.btnDownload.BackColor = System.Drawing.Color.FromArgb(180, 150, 50);
        this.btnDownload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnDownload.Font = new System.Drawing.Font("微软雅黑", 10.5F);
        this.btnDownload.ForeColor = System.Drawing.Color.White;
        this.btnDownload.Location = new System.Drawing.Point(340, 135);
        this.btnDownload.Name = "btnDownload";
        this.btnDownload.Size = new System.Drawing.Size(110, 34);
        this.btnDownload.TabIndex = 14;
        this.btnDownload.Text = "下发到PLC";
        this.btnDownload.UseVisualStyleBackColor = false;
        this.btnDownload.Click += new System.EventHandler(this.btnDownload_Click);
        // 
        // btnDelete
        // 
        this.btnDelete.BackColor = System.Drawing.Color.FromArgb(200, 80, 80);
        this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnDelete.Font = new System.Drawing.Font("微软雅黑", 10.5F);
        this.btnDelete.ForeColor = System.Drawing.Color.White;
        this.btnDelete.Location = new System.Drawing.Point(215, 135);
        this.btnDelete.Name = "btnDelete";
        this.btnDelete.Size = new System.Drawing.Size(90, 34);
        this.btnDelete.TabIndex = 13;
        this.btnDelete.Text = "删除";
        this.btnDelete.UseVisualStyleBackColor = false;
        this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
        // 
        // btnUpdate
        // 
        this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(60, 100, 180);
        this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnUpdate.Font = new System.Drawing.Font("微软雅黑", 10.5F);
        this.btnUpdate.ForeColor = System.Drawing.Color.White;
        this.btnUpdate.Location = new System.Drawing.Point(115, 135);
        this.btnUpdate.Name = "btnUpdate";
        this.btnUpdate.Size = new System.Drawing.Size(90, 34);
        this.btnUpdate.TabIndex = 12;
        this.btnUpdate.Text = "修改";
        this.btnUpdate.UseVisualStyleBackColor = false;
        this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
        // 
        // btnAdd
        // 
        this.btnAdd.BackColor = System.Drawing.Color.FromArgb(50, 150, 100);
        this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnAdd.Font = new System.Drawing.Font("微软雅黑", 10.5F);
        this.btnAdd.ForeColor = System.Drawing.Color.White;
        this.btnAdd.Location = new System.Drawing.Point(15, 135);
        this.btnAdd.Name = "btnAdd";
        this.btnAdd.Size = new System.Drawing.Size(90, 34);
        this.btnAdd.TabIndex = 11;
        this.btnAdd.Text = "新增";
        this.btnAdd.UseVisualStyleBackColor = false;
        this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
        // 
        // numStartByte
        // 
        this.numStartByte.BackColor = System.Drawing.Color.FromArgb(45, 50, 70);
        this.numStartByte.Font = new System.Drawing.Font("微软雅黑", 10.5F);
        this.numStartByte.ForeColor = System.Drawing.Color.White;
        this.numStartByte.Location = new System.Drawing.Point(300, 82);
        this.numStartByte.Maximum = new decimal(new int[] {
        65535,
        0,
        0,
        0});
        this.numStartByte.Name = "numStartByte";
        this.numStartByte.Size = new System.Drawing.Size(90, 34);
        this.numStartByte.TabIndex = 10;
        // 
        // lblStartByte
        // 
        this.lblStartByte.AutoSize = true;
        this.lblStartByte.Font = new System.Drawing.Font("微软雅黑", 10.5F);
        this.lblStartByte.ForeColor = System.Drawing.Color.LightGray;
        this.lblStartByte.Location = new System.Drawing.Point(210, 85);
        this.lblStartByte.Name = "lblStartByte";
        this.lblStartByte.Size = new System.Drawing.Size(80, 25);
        this.lblStartByte.TabIndex = 9;
        this.lblStartByte.Text = "起始字节:";
        // 
        // numDbBlock
        // 
        this.numDbBlock.BackColor = System.Drawing.Color.FromArgb(45, 50, 70);
        this.numDbBlock.Font = new System.Drawing.Font("微软雅黑", 10.5F);
        this.numDbBlock.ForeColor = System.Drawing.Color.White;
        this.numDbBlock.Location = new System.Drawing.Point(95, 82);
        this.numDbBlock.Maximum = new decimal(new int[] {
        65535,
        0,
        0,
        0});
        this.numDbBlock.Name = "numDbBlock";
        this.numDbBlock.Size = new System.Drawing.Size(90, 34);
        this.numDbBlock.TabIndex = 8;
        // 
        // lblDbBlock
        // 
        this.lblDbBlock.AutoSize = true;
        this.lblDbBlock.Font = new System.Drawing.Font("微软雅黑", 10.5F);
        this.lblDbBlock.ForeColor = System.Drawing.Color.LightGray;
        this.lblDbBlock.Location = new System.Drawing.Point(15, 85);
        this.lblDbBlock.Name = "lblDbBlock";
        this.lblDbBlock.Size = new System.Drawing.Size(70, 25);
        this.lblDbBlock.TabIndex = 7;
        this.lblDbBlock.Text = "DB块号:";
        // 
        // txtVersion
        // 
        this.txtVersion.BackColor = System.Drawing.Color.FromArgb(45, 50, 70);
        this.txtVersion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtVersion.Font = new System.Drawing.Font("微软雅黑", 10.5F);
        this.txtVersion.ForeColor = System.Drawing.Color.White;
        this.txtVersion.Location = new System.Drawing.Point(820, 32);
        this.txtVersion.Name = "txtVersion";
        this.txtVersion.Size = new System.Drawing.Size(70, 34);
        this.txtVersion.TabIndex = 6;
        // 
        // lblVersion
        // 
        this.lblVersion.AutoSize = true;
        this.lblVersion.Font = new System.Drawing.Font("微软雅黑", 10.5F);
        this.lblVersion.ForeColor = System.Drawing.Color.LightGray;
        this.lblVersion.Location = new System.Drawing.Point(760, 35);
        this.lblVersion.Name = "lblVersion";
        this.lblVersion.Size = new System.Drawing.Size(50, 25);
        this.lblVersion.TabIndex = 5;
        this.lblVersion.Text = "版本:";
        // 
        // txtProductType
        // 
        this.txtProductType.BackColor = System.Drawing.Color.FromArgb(45, 50, 70);
        this.txtProductType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtProductType.Font = new System.Drawing.Font("微软雅黑", 10.5F);
        this.txtProductType.ForeColor = System.Drawing.Color.White;
        this.txtProductType.Location = new System.Drawing.Point(600, 32);
        this.txtProductType.Name = "txtProductType";
        this.txtProductType.Size = new System.Drawing.Size(140, 34);
        this.txtProductType.TabIndex = 4;
        // 
        // lblProductType
        // 
        this.lblProductType.AutoSize = true;
        this.lblProductType.Font = new System.Drawing.Font("微软雅黑", 10.5F);
        this.lblProductType.ForeColor = System.Drawing.Color.LightGray;
        this.lblProductType.Location = new System.Drawing.Point(520, 35);
        this.lblProductType.Name = "lblProductType";
        this.lblProductType.Size = new System.Drawing.Size(70, 25);
        this.lblProductType.TabIndex = 3;
        this.lblProductType.Text = "产品类型:";
        // 
        // txtRecipeName
        // 
        this.txtRecipeName.BackColor = System.Drawing.Color.FromArgb(45, 50, 70);
        this.txtRecipeName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtRecipeName.Font = new System.Drawing.Font("微软雅黑", 10.5F);
        this.txtRecipeName.ForeColor = System.Drawing.Color.White;
        this.txtRecipeName.Location = new System.Drawing.Point(325, 32);
        this.txtRecipeName.Name = "txtRecipeName";
        this.txtRecipeName.Size = new System.Drawing.Size(180, 34);
        this.txtRecipeName.TabIndex = 2;
        // 
        // lblRecipeName
        // 
        this.lblRecipeName.AutoSize = true;
        this.lblRecipeName.Font = new System.Drawing.Font("微软雅黑", 10.5F);
        this.lblRecipeName.ForeColor = System.Drawing.Color.LightGray;
        this.lblRecipeName.Location = new System.Drawing.Point(260, 35);
        this.lblRecipeName.Name = "lblRecipeName";
        this.lblRecipeName.Size = new System.Drawing.Size(50, 25);
        this.lblRecipeName.TabIndex = 1;
        this.lblRecipeName.Text = "名称:";
        // 
        // txtRecipeCode
        // 
        this.txtRecipeCode.BackColor = System.Drawing.Color.FromArgb(45, 50, 70);
        this.txtRecipeCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtRecipeCode.Font = new System.Drawing.Font("微软雅黑", 10.5F);
        this.txtRecipeCode.ForeColor = System.Drawing.Color.White;
        this.txtRecipeCode.Location = new System.Drawing.Point(85, 32);
        this.txtRecipeCode.Name = "txtRecipeCode";
        this.txtRecipeCode.Size = new System.Drawing.Size(150, 34);
        this.txtRecipeCode.TabIndex = 1;
        // 
        // lblRecipeCode
        // 
        this.lblRecipeCode.AutoSize = true;
        this.lblRecipeCode.Font = new System.Drawing.Font("微软雅黑", 10.5F);
        this.lblRecipeCode.ForeColor = System.Drawing.Color.LightGray;
        this.lblRecipeCode.Location = new System.Drawing.Point(15, 35);
        this.lblRecipeCode.Name = "lblRecipeCode";
        this.lblRecipeCode.Size = new System.Drawing.Size(60, 25);
        this.lblRecipeCode.TabIndex = 0;
        this.lblRecipeCode.Text = "编码:";
        // 
        // grpItems
        // 
        this.grpItems.BackColor = System.Drawing.Color.FromArgb(35, 40, 60);
        this.grpItems.Controls.Add(this.panelItemBtns);
        this.grpItems.Controls.Add(this.dgvItems);
        this.grpItems.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpItems.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
        this.grpItems.ForeColor = System.Drawing.Color.LightSkyBlue;
        this.grpItems.Location = new System.Drawing.Point(0, 220);
        this.grpItems.Name = "grpItems";
        this.grpItems.Size = new System.Drawing.Size(877, 500);
        this.grpItems.TabIndex = 1;
        this.grpItems.TabStop = false;
        this.grpItems.Text = "配方明细";
        // 
        // panelItemBtns
        // 
        this.panelItemBtns.BackColor = System.Drawing.Color.FromArgb(40, 45, 65);
        this.panelItemBtns.Controls.Add(this.btnItemDel);
        this.panelItemBtns.Controls.Add(this.btnItemEdit);
        this.panelItemBtns.Controls.Add(this.btnItemAdd);
        this.panelItemBtns.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.panelItemBtns.Location = new System.Drawing.Point(3, 460);
        this.panelItemBtns.Name = "panelItemBtns";
        this.panelItemBtns.Size = new System.Drawing.Size(871, 37);
        this.panelItemBtns.TabIndex = 1;
        // 
        // btnItemDel
        // 
        this.btnItemDel.BackColor = System.Drawing.Color.FromArgb(200, 80, 80);
        this.btnItemDel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnItemDel.Font = new System.Drawing.Font("微软雅黑", 10.5F);
        this.btnItemDel.ForeColor = System.Drawing.Color.White;
        this.btnItemDel.Location = new System.Drawing.Point(200, 2);
        this.btnItemDel.Name = "btnItemDel";
        this.btnItemDel.Size = new System.Drawing.Size(85, 33);
        this.btnItemDel.TabIndex = 2;
        this.btnItemDel.Text = "删除项";
        this.btnItemDel.UseVisualStyleBackColor = false;
        this.btnItemDel.Click += new System.EventHandler(this.btnItemDel_Click);
        // 
        // btnItemEdit
        // 
        this.btnItemEdit.BackColor = System.Drawing.Color.FromArgb(60, 100, 180);
        this.btnItemEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnItemEdit.Font = new System.Drawing.Font("微软雅黑", 10.5F);
        this.btnItemEdit.ForeColor = System.Drawing.Color.White;
        this.btnItemEdit.Location = new System.Drawing.Point(105, 2);
        this.btnItemEdit.Name = "btnItemEdit";
        this.btnItemEdit.Size = new System.Drawing.Size(85, 33);
        this.btnItemEdit.TabIndex = 1;
        this.btnItemEdit.Text = "修改项";
        this.btnItemEdit.UseVisualStyleBackColor = false;
        this.btnItemEdit.Click += new System.EventHandler(this.btnItemEdit_Click);
        // 
        // btnItemAdd
        // 
        this.btnItemAdd.BackColor = System.Drawing.Color.FromArgb(50, 150, 100);
        this.btnItemAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnItemAdd.Font = new System.Drawing.Font("微软雅黑", 10.5F);
        this.btnItemAdd.ForeColor = System.Drawing.Color.White;
        this.btnItemAdd.Location = new System.Drawing.Point(10, 2);
        this.btnItemAdd.Name = "btnItemAdd";
        this.btnItemAdd.Size = new System.Drawing.Size(85, 33);
        this.btnItemAdd.TabIndex = 0;
        this.btnItemAdd.Text = "新增项";
        this.btnItemAdd.UseVisualStyleBackColor = false;
        this.btnItemAdd.Click += new System.EventHandler(this.btnItemAdd_Click);
        // 
        // dgvItems
        // 
        this.dgvItems.AllowUserToAddRows = false;
        this.dgvItems.BackgroundColor = System.Drawing.Color.FromArgb(40, 45, 65);
        this.dgvItems.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(50, 60, 90);
        this.dgvItems.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.LightSkyBlue;
        this.dgvItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colItemName,
            this.colItemCode,
            this.colItemType,
            this.colItemOffset,
            this.colItemValue,
            this.colItemUnit});
        this.dgvItems.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvItems.Location = new System.Drawing.Point(3, 32);
        this.dgvItems.Name = "dgvItems";
        this.dgvItems.ReadOnly = true;
        this.dgvItems.RowHeadersVisible = false;
        this.dgvItems.RowTemplate.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(40, 45, 65);
        this.dgvItems.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.White;
        this.dgvItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvItems.Size = new System.Drawing.Size(871, 465);
        this.dgvItems.TabIndex = 0;
        // 
        // colItemName
        // 
        this.colItemName.DataPropertyName = "ItemName";
        this.colItemName.HeaderText = "参数名称";
        this.colItemName.Width = 150;
        // 
        // colItemCode
        // 
        this.colItemCode.DataPropertyName = "ItemCode";
        this.colItemCode.HeaderText = "编码";
        this.colItemCode.Width = 120;
        // 
        // colItemType
        // 
        this.colItemType.DataPropertyName = "DataType";
        this.colItemType.HeaderText = "类型";
        this.colItemType.Width = 80;
        // 
        // colItemOffset
        // 
        this.colItemOffset.DataPropertyName = "Offset";
        this.colItemOffset.HeaderText = "偏移";
        this.colItemOffset.Width = 70;
        // 
        // colItemValue
        // 
        this.colItemValue.DataPropertyName = "Value";
        this.colItemValue.HeaderText = "值";
        this.colItemValue.Width = 120;
        // 
        // colItemUnit
        // 
        this.colItemUnit.DataPropertyName = "Unit";
        this.colItemUnit.HeaderText = "单位";
        this.colItemUnit.Width = 80;
        // 
        // RecipeForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(30, 35, 50);
        this.ClientSize = new System.Drawing.Size(1280, 720);
        this.Controls.Add(this.splitContainer1);
        this.Name = "RecipeForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "配方管理";
        this.Load += new System.EventHandler(this.RecipeForm_Load);
        this.splitContainer1.Panel1.ResumeLayout(false);
        this.splitContainer1.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
        this.splitContainer1.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvRecipe)).EndInit();
        this.grpMain.ResumeLayout(false);
        this.grpMain.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numStartByte)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numDbBlock)).EndInit();
        this.grpItems.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
        this.panelItemBtns.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.SplitContainer splitContainer1;
    private System.Windows.Forms.DataGridView dgvRecipe;
    private System.Windows.Forms.DataGridViewTextBoxColumn colId;
    private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
    private System.Windows.Forms.DataGridViewTextBoxColumn colName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colDb;
    private System.Windows.Forms.DataGridViewTextBoxColumn colStart;
    private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
    private System.Windows.Forms.GroupBox grpMain;
    private System.Windows.Forms.Label lblRecipeCode;
    private System.Windows.Forms.TextBox txtRecipeCode;
    private System.Windows.Forms.Label lblRecipeName;
    private System.Windows.Forms.TextBox txtRecipeName;
    private System.Windows.Forms.Label lblProductType;
    private System.Windows.Forms.TextBox txtProductType;
    private System.Windows.Forms.Label lblVersion;
    private System.Windows.Forms.TextBox txtVersion;
    private System.Windows.Forms.Label lblDbBlock;
    private System.Windows.Forms.NumericUpDown numDbBlock;
    private System.Windows.Forms.Label lblStartByte;
    private System.Windows.Forms.NumericUpDown numStartByte;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.Button btnUpdate;
    private System.Windows.Forms.Button btnDelete;
    private System.Windows.Forms.Button btnDownload;
    private System.Windows.Forms.Button btnImport;
    private System.Windows.Forms.Button btnExport;
    private System.Windows.Forms.GroupBox grpItems;
    private System.Windows.Forms.DataGridView dgvItems;
    private System.Windows.Forms.DataGridViewTextBoxColumn colItemName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colItemCode;
    private System.Windows.Forms.DataGridViewTextBoxColumn colItemType;
    private System.Windows.Forms.DataGridViewTextBoxColumn colItemOffset;
    private System.Windows.Forms.DataGridViewTextBoxColumn colItemValue;
    private System.Windows.Forms.DataGridViewTextBoxColumn colItemUnit;
    private System.Windows.Forms.Panel panelItemBtns;
    private System.Windows.Forms.Button btnItemAdd;
    private System.Windows.Forms.Button btnItemEdit;
    private System.Windows.Forms.Button btnItemDel;
}