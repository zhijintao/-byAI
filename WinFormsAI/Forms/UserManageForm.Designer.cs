namespace WinFormsAI.Forms;

partial class UserManageForm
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
        this.components = new System.ComponentModel.Container();
        this.dgv = new System.Windows.Forms.DataGridView();
        this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colUserName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colRealName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colRoleName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colLastLogin = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.panelRight = new System.Windows.Forms.Panel();
        this.grpEdit = new System.Windows.Forms.GroupBox();
        this.lblId = new System.Windows.Forms.Label();
        this.lblIdValue = new System.Windows.Forms.Label();
        this.lblUserName = new System.Windows.Forms.Label();
        this.txtUserName = new System.Windows.Forms.TextBox();
        this.lblRealName = new System.Windows.Forms.Label();
        this.txtRealName = new System.Windows.Forms.TextBox();
        this.lblRole = new System.Windows.Forms.Label();
        this.cmbRole = new System.Windows.Forms.ComboBox();
        this.lblPhone = new System.Windows.Forms.Label();
        this.txtPhone = new System.Windows.Forms.TextBox();
        this.lblEmail = new System.Windows.Forms.Label();
        this.txtEmail = new System.Windows.Forms.TextBox();
        this.lblRemark = new System.Windows.Forms.Label();
        this.txtRemark = new System.Windows.Forms.TextBox();
        this.chkStatus = new System.Windows.Forms.CheckBox();
        this.btnAdd = new System.Windows.Forms.Button();
        this.btnUpdate = new System.Windows.Forms.Button();
        this.btnReset = new System.Windows.Forms.Button();
        this.btnDelete = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
        this.panelRight.SuspendLayout();
        this.grpEdit.SuspendLayout();
        this.SuspendLayout();
        //
        // dgv
        //
        this.dgv.AllowUserToAddRows = false;
        this.dgv.BackgroundColor = Color.FromArgb(40, 45, 65);
        this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId, this.colUserName, this.colRealName, this.colRoleName, this.colPhone, this.colStatus, this.colLastLogin });
        this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgv.ReadOnly = true;
        this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgv.ForeColor = Color.White;
        this.dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(50, 60, 90);
        this.dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.LightSkyBlue;
        this.dgv.RowTemplate.DefaultCellStyle.BackColor = Color.FromArgb(40, 45, 65);
        this.dgv.RowTemplate.DefaultCellStyle.ForeColor = Color.White;
        this.dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(35, 40, 60);
        this.dgv.SelectionChanged += new System.EventHandler(this.dgv_SelectionChanged);
        //
        // colId
        //
        this.colId.HeaderText = "ID"; this.colId.DataPropertyName = "Id"; this.colId.Width = 50;
        //
        // colUserName
        //
        this.colUserName.HeaderText = "用户名"; this.colUserName.DataPropertyName = "UserName"; this.colUserName.Width = 120;
        //
        // colRealName
        //
        this.colRealName.HeaderText = "姓名"; this.colRealName.DataPropertyName = "RealName"; this.colRealName.Width = 110;
        //
        // colRoleName
        //
        this.colRoleName.HeaderText = "角色"; this.colRoleName.DataPropertyName = "RoleName"; this.colRoleName.Width = 100;
        //
        // colPhone
        //
        this.colPhone.HeaderText = "电话"; this.colPhone.DataPropertyName = "Phone"; this.colPhone.Width = 120;
        //
        // colStatus
        //
        this.colStatus.HeaderText = "状态"; this.colStatus.DataPropertyName = "Status"; this.colStatus.Width = 70;
        //
        // colLastLogin
        //
        this.colLastLogin.HeaderText = "最后登录"; this.colLastLogin.DataPropertyName = "LastLoginTime"; this.colLastLogin.Width = 160;
        //
        // panelRight
        //
        this.panelRight.Dock = System.Windows.Forms.DockStyle.Right;
        this.panelRight.Width = 340;
        this.panelRight.BackColor = Color.FromArgb(35, 40, 60);
        this.panelRight.Controls.Add(this.grpEdit);
        //
        // grpEdit
        //
        this.grpEdit.Controls.Add(this.lblId);
        this.grpEdit.Controls.Add(this.lblIdValue);
        this.grpEdit.Controls.Add(this.lblUserName);
        this.grpEdit.Controls.Add(this.txtUserName);
        this.grpEdit.Controls.Add(this.lblRealName);
        this.grpEdit.Controls.Add(this.txtRealName);
        this.grpEdit.Controls.Add(this.lblRole);
        this.grpEdit.Controls.Add(this.cmbRole);
        this.grpEdit.Controls.Add(this.lblPhone);
        this.grpEdit.Controls.Add(this.txtPhone);
        this.grpEdit.Controls.Add(this.lblEmail);
        this.grpEdit.Controls.Add(this.txtEmail);
        this.grpEdit.Controls.Add(this.lblRemark);
        this.grpEdit.Controls.Add(this.txtRemark);
        this.grpEdit.Controls.Add(this.chkStatus);
        this.grpEdit.Controls.Add(this.btnAdd);
        this.grpEdit.Controls.Add(this.btnUpdate);
        this.grpEdit.Controls.Add(this.btnReset);
        this.grpEdit.Controls.Add(this.btnDelete);
        this.grpEdit.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpEdit.Text = "用户编辑";
        this.grpEdit.Padding = new System.Windows.Forms.Padding(15);
        this.grpEdit.ForeColor = Color.LightSkyBlue;
        this.grpEdit.Font = new Font("微软雅黑", 11F, FontStyle.Bold);
        this.grpEdit.BackColor = Color.FromArgb(35, 40, 60);
        //
        // lblId
        //
        this.lblId.Text = "ID:";
        this.lblId.Left = 20;
        this.lblId.Top = 32;
        this.lblId.AutoSize = true;
        this.lblId.ForeColor = Color.LightGray;
        this.lblId.Font = new Font("微软雅黑", 10.5F);
        //
        // lblIdValue
        //
        this.lblIdValue.Text = "";
        this.lblIdValue.Left = 70;
        this.lblIdValue.Top = 32;
        this.lblIdValue.AutoSize = true;
        this.lblIdValue.ForeColor = Color.LightGray;
        this.lblIdValue.Font = new Font("微软雅黑", 10.5F);
        //
        // lblUserName
        //
        this.lblUserName.Text = "用户名:";
        this.lblUserName.Left = 20;
        this.lblUserName.Top = 70;
        this.lblUserName.AutoSize = true;
        this.lblUserName.ForeColor = Color.LightGray;
        this.lblUserName.Font = new Font("微软雅黑", 10.5F);
        //
        // txtUserName
        //
        this.txtUserName.Left = 95;
        this.txtUserName.Top = 67;
        this.txtUserName.Width = 235;
        this.txtUserName.Height = 34;
        this.txtUserName.Font = new Font("微软雅黑", 10.5F);
        this.txtUserName.ForeColor = Color.White;
        this.txtUserName.BackColor = Color.FromArgb(45, 50, 70);
        this.txtUserName.BorderStyle = BorderStyle.FixedSingle;
        //
        // lblRealName
        //
        this.lblRealName.Text = "姓名:";
        this.lblRealName.Left = 20;
        this.lblRealName.Top = 112;
        this.lblRealName.AutoSize = true;
        this.lblRealName.ForeColor = Color.LightGray;
        this.lblRealName.Font = new Font("微软雅黑", 10.5F);
        //
        // txtRealName
        //
        this.txtRealName.Left = 95;
        this.txtRealName.Top = 109;
        this.txtRealName.Width = 235;
        this.txtRealName.Height = 34;
        this.txtRealName.Font = new Font("微软雅黑", 10.5F);
        this.txtRealName.ForeColor = Color.White;
        this.txtRealName.BackColor = Color.FromArgb(45, 50, 70);
        this.txtRealName.BorderStyle = BorderStyle.FixedSingle;
        //
        // lblRole
        //
        this.lblRole.Text = "角色:";
        this.lblRole.Left = 20;
        this.lblRole.Top = 154;
        this.lblRole.AutoSize = true;
        this.lblRole.ForeColor = Color.LightGray;
        this.lblRole.Font = new Font("微软雅黑", 10.5F);
        //
        // cmbRole
        //
        this.cmbRole.Left = 95;
        this.cmbRole.Top = 151;
        this.cmbRole.Width = 235;
        this.cmbRole.Height = 34;
        this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbRole.Font = new Font("微软雅黑", 10.5F);
        this.cmbRole.ForeColor = Color.White;
        this.cmbRole.BackColor = Color.FromArgb(45, 50, 70);
        //
        // lblPhone
        //
        this.lblPhone.Text = "电话:";
        this.lblPhone.Left = 20;
        this.lblPhone.Top = 196;
        this.lblPhone.AutoSize = true;
        this.lblPhone.ForeColor = Color.LightGray;
        this.lblPhone.Font = new Font("微软雅黑", 10.5F);
        //
        // txtPhone
        //
        this.txtPhone.Left = 95;
        this.txtPhone.Top = 193;
        this.txtPhone.Width = 235;
        this.txtPhone.Height = 34;
        this.txtPhone.Font = new Font("微软雅黑", 10.5F);
        this.txtPhone.ForeColor = Color.White;
        this.txtPhone.BackColor = Color.FromArgb(45, 50, 70);
        this.txtPhone.BorderStyle = BorderStyle.FixedSingle;
        //
        // lblEmail
        //
        this.lblEmail.Text = "邮箱:";
        this.lblEmail.Left = 20;
        this.lblEmail.Top = 238;
        this.lblEmail.AutoSize = true;
        this.lblEmail.ForeColor = Color.LightGray;
        this.lblEmail.Font = new Font("微软雅黑", 10.5F);
        //
        // txtEmail
        //
        this.txtEmail.Left = 95;
        this.txtEmail.Top = 235;
        this.txtEmail.Width = 235;
        this.txtEmail.Height = 34;
        this.txtEmail.Font = new Font("微软雅黑", 10.5F);
        this.txtEmail.ForeColor = Color.White;
        this.txtEmail.BackColor = Color.FromArgb(45, 50, 70);
        this.txtEmail.BorderStyle = BorderStyle.FixedSingle;
        //
        // lblRemark
        //
        this.lblRemark.Text = "备注:";
        this.lblRemark.Left = 20;
        this.lblRemark.Top = 280;
        this.lblRemark.AutoSize = true;
        this.lblRemark.ForeColor = Color.LightGray;
        this.lblRemark.Font = new Font("微软雅黑", 10.5F);
        //
        // txtRemark
        //
        this.txtRemark.Left = 95;
        this.txtRemark.Top = 277;
        this.txtRemark.Width = 235;
        this.txtRemark.Height = 34;
        this.txtRemark.Font = new Font("微软雅黑", 10.5F);
        this.txtRemark.ForeColor = Color.White;
        this.txtRemark.BackColor = Color.FromArgb(45, 50, 70);
        this.txtRemark.BorderStyle = BorderStyle.FixedSingle;
        //
        // chkStatus
        //
        this.chkStatus.Text = "启用";
        this.chkStatus.Left = 95;
        this.chkStatus.Top = 318;
        this.chkStatus.AutoSize = true;
        this.chkStatus.ForeColor = Color.LightGray;
        this.chkStatus.Font = new Font("微软雅黑", 10.5F);
        this.chkStatus.BackColor = Color.Transparent;
        //
        // btnAdd
        //
        this.btnAdd.Text = "新增";
        this.btnAdd.Left = 20;
        this.btnAdd.Top = 355;
        this.btnAdd.Width = 140;
        this.btnAdd.Height = 36;
        this.btnAdd.Font = new Font("微软雅黑", 10.5F);
        this.btnAdd.ForeColor = Color.White;
        this.btnAdd.BackColor = Color.FromArgb(50, 150, 100);
        this.btnAdd.FlatStyle = FlatStyle.Flat;
        this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
        //
        // btnUpdate
        //
        this.btnUpdate.Text = "修改";
        this.btnUpdate.Left = 175;
        this.btnUpdate.Top = 355;
        this.btnUpdate.Width = 140;
        this.btnUpdate.Height = 36;
        this.btnUpdate.Font = new Font("微软雅黑", 10.5F);
        this.btnUpdate.ForeColor = Color.White;
        this.btnUpdate.BackColor = Color.FromArgb(60, 100, 180);
        this.btnUpdate.FlatStyle = FlatStyle.Flat;
        this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
        //
        // btnReset
        //
        this.btnReset.Text = "重置密码";
        this.btnReset.Left = 20;
        this.btnReset.Top = 400;
        this.btnReset.Width = 140;
        this.btnReset.Height = 36;
        this.btnReset.Font = new Font("微软雅黑", 10.5F);
        this.btnReset.ForeColor = Color.White;
        this.btnReset.BackColor = Color.FromArgb(180, 150, 50);
        this.btnReset.FlatStyle = FlatStyle.Flat;
        this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
        //
        // btnDelete
        //
        this.btnDelete.Text = "删除";
        this.btnDelete.Left = 175;
        this.btnDelete.Top = 400;
        this.btnDelete.Width = 140;
        this.btnDelete.Height = 36;
        this.btnDelete.Font = new Font("微软雅黑", 10.5F);
        this.btnDelete.ForeColor = Color.White;
        this.btnDelete.BackColor = Color.FromArgb(200, 80, 80);
        this.btnDelete.FlatStyle = FlatStyle.Flat;
        this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
        //
        // UserManageForm
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1280, 720);
        this.Controls.Add(this.dgv);
        this.Controls.Add(this.panelRight);
        this.Name = "UserManageForm";
        this.Text = "用户管理";
        this.BackColor = Color.FromArgb(30, 35, 50);
        this.Load += new System.EventHandler(this.UserManageForm_Load);
        ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
        this.panelRight.ResumeLayout(false);
        this.grpEdit.ResumeLayout(false);
        this.grpEdit.PerformLayout();
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.DataGridView dgv;
    private System.Windows.Forms.DataGridViewTextBoxColumn colId;
    private System.Windows.Forms.DataGridViewTextBoxColumn colUserName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colRealName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colRoleName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPhone;
    private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
    private System.Windows.Forms.DataGridViewTextBoxColumn colLastLogin;
    private System.Windows.Forms.Panel panelRight;
    private System.Windows.Forms.GroupBox grpEdit;
    private System.Windows.Forms.Label lblId;
    private System.Windows.Forms.Label lblIdValue;
    private System.Windows.Forms.Label lblUserName;
    private System.Windows.Forms.TextBox txtUserName;
    private System.Windows.Forms.Label lblRealName;
    private System.Windows.Forms.TextBox txtRealName;
    private System.Windows.Forms.Label lblRole;
    private System.Windows.Forms.ComboBox cmbRole;
    private System.Windows.Forms.Label lblPhone;
    private System.Windows.Forms.TextBox txtPhone;
    private System.Windows.Forms.Label lblEmail;
    private System.Windows.Forms.TextBox txtEmail;
    private System.Windows.Forms.Label lblRemark;
    private System.Windows.Forms.TextBox txtRemark;
    private System.Windows.Forms.CheckBox chkStatus;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.Button btnUpdate;
    private System.Windows.Forms.Button btnReset;
    private System.Windows.Forms.Button btnDelete;
}