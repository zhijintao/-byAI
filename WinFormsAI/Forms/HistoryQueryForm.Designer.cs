namespace WinFormsAI.Forms;

partial class HistoryQueryForm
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
        this.panelTop = new System.Windows.Forms.Panel();
        this.lblStart = new System.Windows.Forms.Label();
        this.dtpStart = new System.Windows.Forms.DateTimePicker();
        this.lblEnd = new System.Windows.Forms.Label();
        this.dtpEnd = new System.Windows.Forms.DateTimePicker();
        this.lblTag = new System.Windows.Forms.Label();
        this.cmbTag = new System.Windows.Forms.ComboBox();
        this.btnQuery = new System.Windows.Forms.Button();
        this.btnExport = new System.Windows.Forms.Button();
        this.dgvHistory = new System.Windows.Forms.DataGridView();
        this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colTagCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colTagName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.panelBottom = new System.Windows.Forms.Panel();
        this.btnFirst = new System.Windows.Forms.Button();
        this.btnPrev = new System.Windows.Forms.Button();
        this.btnNext = new System.Windows.Forms.Button();
        this.btnLast = new System.Windows.Forms.Button();
        this.lblPage = new System.Windows.Forms.Label();
        this.lblPageSize = new System.Windows.Forms.Label();
        this.cmbPageSize = new System.Windows.Forms.ComboBox();
        this.panelTop.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).BeginInit();
        this.panelBottom.SuspendLayout();
        this.SuspendLayout();
        //
        // panelTop
        //
        this.panelTop.BackColor = System.Drawing.Color.FromArgb(60, 90, 130);
        this.panelTop.Controls.Add(this.lblStart);
        this.panelTop.Controls.Add(this.dtpStart);
        this.panelTop.Controls.Add(this.lblEnd);
        this.panelTop.Controls.Add(this.dtpEnd);
        this.panelTop.Controls.Add(this.lblTag);
        this.panelTop.Controls.Add(this.cmbTag);
        this.panelTop.Controls.Add(this.btnQuery);
        this.panelTop.Controls.Add(this.btnExport);
        this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
        this.panelTop.Location = new System.Drawing.Point(0, 0);
        this.panelTop.Size = new System.Drawing.Size(1100, 50);
        //
        // lblStart
        //
        this.lblStart.AutoSize = true;
        this.lblStart.Font = new System.Drawing.Font("微软雅黑", 9F);
        this.lblStart.ForeColor = System.Drawing.Color.White;
        this.lblStart.Location = new System.Drawing.Point(12, 18);
        this.lblStart.Text = "开始:";
        //
        // dtpStart
        //
        this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        this.dtpStart.CustomFormat = "yyyy-MM-dd HH:mm:ss";
        this.dtpStart.Location = new System.Drawing.Point(55, 14);
        this.dtpStart.Size = new System.Drawing.Size(180, 25);
        //
        // lblEnd
        //
        this.lblEnd.AutoSize = true;
        this.lblEnd.Font = new System.Drawing.Font("微软雅黑", 9F);
        this.lblEnd.ForeColor = System.Drawing.Color.White;
        this.lblEnd.Location = new System.Drawing.Point(245, 18);
        this.lblEnd.Text = "结束:";
        //
        // dtpEnd
        //
        this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        this.dtpEnd.CustomFormat = "yyyy-MM-dd HH:mm:ss";
        this.dtpEnd.Location = new System.Drawing.Point(288, 14);
        this.dtpEnd.Size = new System.Drawing.Size(180, 25);
        //
        // lblTag
        //
        this.lblTag.AutoSize = true;
        this.lblTag.Font = new System.Drawing.Font("微软雅黑", 9F);
        this.lblTag.ForeColor = System.Drawing.Color.White;
        this.lblTag.Location = new System.Drawing.Point(478, 18);
        this.lblTag.Text = "点位:";
        //
        // cmbTag
        //
        this.cmbTag.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbTag.Location = new System.Drawing.Point(521, 14);
        this.cmbTag.Size = new System.Drawing.Size(160, 25);
        //
        // btnQuery
        //
        this.btnQuery.Location = new System.Drawing.Point(695, 12);
        this.btnQuery.Size = new System.Drawing.Size(75, 28);
        this.btnQuery.Text = "查询";
        this.btnQuery.Click += new System.EventHandler(this.btnQuery_Click);
        //
        // btnExport
        //
        this.btnExport.Location = new System.Drawing.Point(780, 12);
        this.btnExport.Size = new System.Drawing.Size(90, 28);
        this.btnExport.Text = "导出CSV";
        this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
        //
        // dgvHistory
        //
        this.dgvHistory.AllowUserToAddRows = false;
        this.dgvHistory.AllowUserToDeleteRows = false;
        this.dgvHistory.BackgroundColor = System.Drawing.Color.White;
        this.dgvHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvHistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId, this.colTagCode, this.colTagName, this.colValue, this.colUnit, this.colTime });
        this.dgvHistory.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvHistory.Location = new System.Drawing.Point(0, 50);
        this.dgvHistory.ReadOnly = true;
        //this.dgvHistory.RowHeadersWidth = 30;
        this.dgvHistory.Size = new System.Drawing.Size(1100, 520);
        //
        // colId
        //
        this.colId.HeaderText = "ID";
        this.colId.DataPropertyName = "Id";
        this.colId.Width = 100;
        //
        // colTagCode
        //
        this.colTagCode.HeaderText = "点位编码";
        this.colTagCode.DataPropertyName = "TagCode";
        this.colTagCode.Width = 150;
        //
        // colTagName
        //
        this.colTagName.HeaderText = "点位名称";
        this.colTagName.DataPropertyName = "TagName";
        this.colTagName.Width = 100;
        //
        // colValue
        //
        this.colValue.HeaderText = "数值";
        this.colValue.DataPropertyName = "Value";
        this.colValue.Width = 100;
        //
        // colUnit
        //
        this.colUnit.HeaderText = "单位";
        this.colUnit.DataPropertyName = "Unit";
        this.colUnit.Width = 100;
        //
        // colTime
        //
        this.colTime.HeaderText = "采集时间";
        this.colTime.DataPropertyName = "RecordTime";
        this.colTime.Width = 220;
        //
        // panelBottom
        //
        this.panelBottom.BackColor = System.Drawing.Color.FromArgb(230, 235, 245);
        this.panelBottom.Controls.Add(this.btnFirst);
        this.panelBottom.Controls.Add(this.btnPrev);
        this.panelBottom.Controls.Add(this.btnNext);
        this.panelBottom.Controls.Add(this.btnLast);
        this.panelBottom.Controls.Add(this.lblPage);
        this.panelBottom.Controls.Add(this.lblPageSize);
        this.panelBottom.Controls.Add(this.cmbPageSize);
        this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.panelBottom.Location = new System.Drawing.Point(0, 570);
        this.panelBottom.Size = new System.Drawing.Size(1100, 40);
        //
        // btnFirst
        //
        this.btnFirst.Location = new System.Drawing.Point(20, 7);
        this.btnFirst.Size = new System.Drawing.Size(50, 26);
        this.btnFirst.Text = "首页";
        this.btnFirst.Click += new System.EventHandler(this.btnFirst_Click);
        //
        // btnPrev
        //
        this.btnPrev.Location = new System.Drawing.Point(80, 7);
        this.btnPrev.Size = new System.Drawing.Size(50, 26);
        this.btnPrev.Text = "上页";
        this.btnPrev.Click += new System.EventHandler(this.btnPrev_Click);
        //
        // btnNext
        //
        this.btnNext.Location = new System.Drawing.Point(140, 7);
        this.btnNext.Size = new System.Drawing.Size(50, 26);
        this.btnNext.Text = "下页";
        this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
        //
        // btnLast
        //
        this.btnLast.Location = new System.Drawing.Point(200, 7);
        this.btnLast.Size = new System.Drawing.Size(50, 26);
        this.btnLast.Text = "尾页";
        this.btnLast.Click += new System.EventHandler(this.btnLast_Click);
        //
        // lblPage
        //
        this.lblPage.AutoSize = true;
        this.lblPage.Font = new System.Drawing.Font("微软雅黑", 9F);
        this.lblPage.Location = new System.Drawing.Point(270, 13);
        this.lblPage.Text = "第 1 / 1 页    共 0 条";
        //
        // lblPageSize
        //
        this.lblPageSize.AutoSize = true;
        this.lblPageSize.Font = new System.Drawing.Font("微软雅黑", 9F);
        this.lblPageSize.Location = new System.Drawing.Point(820, 13);
        this.lblPageSize.Text = "每页:";
        //
        // cmbPageSize
        //
        this.cmbPageSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbPageSize.Items.AddRange(new object[] { "50", "100", "200", "500" });
        this.cmbPageSize.Location = new System.Drawing.Point(860, 9);
        this.cmbPageSize.Size = new System.Drawing.Size(70, 25);
        this.cmbPageSize.SelectedIndexChanged += new System.EventHandler(this.cmbPageSize_SelectedIndexChanged);
        //
        // HistoryQueryForm
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1100, 610);
        this.Controls.Add(this.dgvHistory);
        this.Controls.Add(this.panelTop);
        this.Controls.Add(this.panelBottom);
        this.Name = "HistoryQueryForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "历史查询";
        this.Load += new System.EventHandler(this.HistoryQueryForm_Load);
        this.panelTop.ResumeLayout(false);
        this.panelTop.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).EndInit();
        this.panelBottom.ResumeLayout(false);
        this.panelBottom.PerformLayout();
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel panelTop;
    private System.Windows.Forms.Label lblStart;
    private System.Windows.Forms.DateTimePicker dtpStart;
    private System.Windows.Forms.Label lblEnd;
    private System.Windows.Forms.DateTimePicker dtpEnd;
    private System.Windows.Forms.Label lblTag;
    private System.Windows.Forms.ComboBox cmbTag;
    private System.Windows.Forms.Button btnQuery;
    private System.Windows.Forms.Button btnExport;
    private System.Windows.Forms.DataGridView dgvHistory;
    private System.Windows.Forms.DataGridViewTextBoxColumn colId;
    private System.Windows.Forms.DataGridViewTextBoxColumn colTagCode;
    private System.Windows.Forms.DataGridViewTextBoxColumn colTagName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colValue;
    private System.Windows.Forms.DataGridViewTextBoxColumn colUnit;
    private System.Windows.Forms.DataGridViewTextBoxColumn colTime;
    private System.Windows.Forms.Panel panelBottom;
    private System.Windows.Forms.Button btnFirst;
    private System.Windows.Forms.Button btnPrev;
    private System.Windows.Forms.Button btnNext;
    private System.Windows.Forms.Button btnLast;
    private System.Windows.Forms.Label lblPage;
    private System.Windows.Forms.Label lblPageSize;
    private System.Windows.Forms.ComboBox cmbPageSize;
}
