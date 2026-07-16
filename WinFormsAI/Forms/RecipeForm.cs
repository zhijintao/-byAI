using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using WinFormsAI.Common;
using WinFormsAI.DbContext;
using WinFormsAI.Entities;

namespace WinFormsAI.Forms;

/// <summary>
/// 配方管理窗体：配方增删改查、Excel 导入导出（NPOI）、下发到 PLC 指定 DB 块
/// </summary>
public partial class RecipeForm : Form
{
    private static readonly NLog.Logger _logger = NLog.LogManager.GetLogger("Operation");

    private int _currentRecipeId = 0;

    public RecipeForm()
    {
        InitializeComponent();
        Text = "配方管理";
        WindowState = FormWindowState.Maximized;
    }

    private void RecipeForm_Load(object sender, EventArgs e)
    {
        // 按钮权限控制（Tag=perm:xxx）
        btnDownload.Tag = "perm:btn_recipe_download";
        btnImport.Tag = "perm:btn_recipe_import";
        btnExport.Tag = "perm:btn_recipe_export";
        PermissionManager.ApplyToForm(this);

        LoadRecipes();
    }

    /// <summary>加载配方列表</summary>
    private void LoadRecipes()
    {
        try
        {
            var db = SqlSugarContext.Instance.Db;
            var list = db.Queryable<Recipe>().OrderBy(r => r.Id).ToList();
            dgvRecipe.AutoGenerateColumns = false;
            dgvRecipe.DataSource = list;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "[配方] 加载列表失败");
            MessageBox.Show("加载配方失败: " + ex.Message);
        }
    }

    private void dgvRecipe_SelectionChanged(object sender, EventArgs e)
    {
        if (dgvRecipe.CurrentRow?.DataBoundItem is Recipe r)
        {
            _currentRecipeId = r.Id;
            LoadRecipeItems(r.Id);
            txtRecipeCode.Text = r.RecipeCode;
            txtRecipeName.Text = r.RecipeName;
            txtProductType.Text = r.ProductType;
            txtVersion.Text = r.Version;
            numDbBlock.Value = r.DbBlock;
            numStartByte.Value = r.StartByte;
        }
    }

    /// <summary>加载配方明细</summary>
    private void LoadRecipeItems(int recipeId)
    {
        var db = SqlSugarContext.Instance.Db;
        var items = db.Queryable<RecipeItem>().Where(i => i.RecipeId == recipeId).OrderBy(i => i.Offset).ToList();
        dgvItems.AutoGenerateColumns = false;
        dgvItems.DataSource = items;
    }

    #region 配方主表增删改

    private void btnAdd_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtRecipeCode.Text))
        {
            MessageBox.Show("请输入配方编码"); return;
        }
        try
        {
            var db = SqlSugarContext.Instance.Db;
            if (db.Queryable<Recipe>().Any(r => r.RecipeCode == txtRecipeCode.Text.Trim()))
            {
                MessageBox.Show("配方编码已存在"); return;
            }
            var r = new Recipe
            {
                RecipeCode = txtRecipeCode.Text.Trim(),
                RecipeName = txtRecipeName.Text.Trim(),
                ProductType = txtProductType.Text.Trim(),
                Version = txtVersion.Text.Trim(),
                DbBlock = (int)numDbBlock.Value,
                StartByte = (int)numStartByte.Value,
                Status = 1,
                CreateBy = Global.CurrentUser?.UserName,
                CreateTime = DateTime.Now
            };
            var id = db.Insertable(r).ExecuteReturnIdentity();
            _logger.Info($"[配方] 新增配方 {r.RecipeCode} id={id}");
            LoadRecipes();
            // 选中新增
            foreach (DataGridViewRow row in dgvRecipe.Rows)
                if (row.DataBoundItem is Recipe x && x.Id == id) { row.Selected = true; break; }
        }
        catch (Exception ex) { MessageBox.Show("新增失败: " + ex.Message); }
    }

    private void btnUpdate_Click(object sender, EventArgs e)
    {
        if (_currentRecipeId <= 0) { MessageBox.Show("请先选择配方"); return; }
        try
        {
            var db = SqlSugarContext.Instance.Db;
            var r = db.Queryable<Recipe>().InSingle(_currentRecipeId);
            r.RecipeName = txtRecipeName.Text.Trim();
            r.ProductType = txtProductType.Text.Trim();
            r.Version = txtVersion.Text.Trim();
            r.DbBlock = (int)numDbBlock.Value;
            r.StartByte = (int)numStartByte.Value;
            r.UpdateTime = DateTime.Now;
            db.Updateable(r).ExecuteCommand();
            _logger.Info($"[配方] 修改配方 id={r.Id}");
            LoadRecipes();
        }
        catch (Exception ex) { MessageBox.Show("修改失败: " + ex.Message); }
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (_currentRecipeId <= 0) return;
        if (MessageBox.Show("确定删除该配方及其明细？", "确认", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        try
        {
            var db = SqlSugarContext.Instance.Db;
            db.Deleteable<RecipeItem>().Where(i => i.RecipeId == _currentRecipeId).ExecuteCommand();
            db.Deleteable<Recipe>().Where(r => r.Id == _currentRecipeId).ExecuteCommand();
            _logger.Info($"[配方] 删除配方 id={_currentRecipeId}");
            _currentRecipeId = 0;
            LoadRecipes();
            dgvItems.DataSource = null;
        }
        catch (Exception ex) { MessageBox.Show("删除失败: " + ex.Message); }
    }

    #endregion

    #region 配方明细增删改

    private void btnItemAdd_Click(object sender, EventArgs e)
    {
        if (_currentRecipeId <= 0) { MessageBox.Show("请先选择配方"); return; }
        using var f = new RecipeItemEditForm();
        if (f.ShowDialog() == DialogResult.OK)
        {
            var it = f.Item;
            it.RecipeId = _currentRecipeId;
            SqlSugarContext.Instance.Db.Insertable(it).ExecuteCommand();
            LoadRecipeItems(_currentRecipeId);
        }
    }

    private void btnItemEdit_Click(object sender, EventArgs e)
    {
        if (dgvItems.CurrentRow?.DataBoundItem is not RecipeItem it) return;
        using var f = new RecipeItemEditForm();
        f.Item = it;
        if (f.ShowDialog() == DialogResult.OK)
        {
            SqlSugarContext.Instance.Db.Updateable(f.Item).ExecuteCommand();
            LoadRecipeItems(_currentRecipeId);
        }
    }

    private void btnItemDel_Click(object sender, EventArgs e)
    {
        if (dgvItems.CurrentRow?.DataBoundItem is not RecipeItem it) return;
        if (MessageBox.Show("确定删除该参数项？", "确认", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        SqlSugarContext.Instance.Db.Deleteable(it).ExecuteCommand();
        LoadRecipeItems(_currentRecipeId);
    }

    #endregion

    #region 下发到 PLC

    private void btnDownload_Click(object sender, EventArgs e)
    {
        if (_currentRecipeId <= 0) { MessageBox.Show("请先选择配方"); return; }
        if (Global.PlcService == null || !Global.PlcService.IsConnected)
        {
            if (MessageBox.Show("PLC 未连接，是否仍模拟下发（仅写日志）？", "提示", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        }
        try
        {
            var db = SqlSugarContext.Instance.Db;
            var recipe = db.Queryable<Recipe>().InSingle(_currentRecipeId);
            var items = db.Queryable<RecipeItem>().Where(i => i.RecipeId == _currentRecipeId).OrderBy(i => i.Offset).ToList();
            if (items.Count == 0) { MessageBox.Show("该配方没有明细项"); return; }

            // 计算总长度：最大 offset + 类型长度 - startByte
            int maxEnd = items.Max(i => i.Offset + TypeLength(i.DataType));
            int totalLength = maxEnd - recipe.StartByte;
            if (totalLength <= 0) totalLength = items.Sum(i => TypeLength(i.DataType));

            if (Global.PlcService != null && Global.PlcService.IsConnected)
            {
                var result = Global.PlcService.DownloadRecipeToPlc(recipe.DbBlock, recipe.StartByte, totalLength, items);
                if (result.IsSuccess)
                    MessageBox.Show($"配方已成功下发到 DB{recipe.DbBlock}，共 {items.Count} 项 {totalLength} 字节", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("下发失败: " + result.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                _logger.Info($"[配方] (模拟)下发配方 {recipe.RecipeCode} 到 DB{recipe.DbBlock}，{items.Count} 项 {totalLength} 字节");
                MessageBox.Show($"(模拟)配方已下发到 DB{recipe.DbBlock}，共 {items.Count} 项 {totalLength} 字节", "模拟成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "[配方] 下发异常");
            MessageBox.Show("下发异常: " + ex.Message);
        }
    }

    private static int TypeLength(string type) => type switch
    {
        "Bool" => 1,
        "Int16" or "UInt16" => 2,
        "Int32" or "UInt32" or "Float" => 4,
        "Double" => 8,
        "String" => 20,
        _ => 4
    };

    #endregion

    #region Excel 导入导出（NPOI）

    private void btnExport_Click(object sender, EventArgs e)
    {
        if (_currentRecipeId <= 0) { MessageBox.Show("请先选择配方"); return; }
        using var sfd = new SaveFileDialog { Filter = "Excel|*.xlsx", FileName = $"配方_{txtRecipeCode.Text}.xlsx" };
        if (sfd.ShowDialog() != DialogResult.OK) return;
        try
        {
            var db = SqlSugarContext.Instance.Db;
            var recipe = db.Queryable<Recipe>().InSingle(_currentRecipeId);
            var items = db.Queryable<RecipeItem>().Where(i => i.RecipeId == _currentRecipeId).OrderBy(i => i.Offset).ToList();

            IWorkbook wb = new XSSFWorkbook();
            var sheet = wb.CreateSheet("Recipe");
            // 主信息
            sheet.CreateRow(0).CreateCell(0).SetCellValue($"配方:{recipe.RecipeCode}  名称:{recipe.RecipeName}  DB块:{recipe.DbBlock}  起始:{recipe.StartByte}");
            // 表头
            var header = sheet.CreateRow(1);
            string[] cols = { "参数名称", "参数编码", "数据类型", "偏移", "位偏移", "值", "单位", "最小", "最大", "备注" };
            for (int i = 0; i < cols.Length; i++) header.CreateCell(i).SetCellValue(cols[i]);
            // 数据
            for (int i = 0; i < items.Count; i++)
            {
                var r = sheet.CreateRow(i + 2);
                var it = items[i];
                r.CreateCell(0).SetCellValue(it.ItemName);
                r.CreateCell(1).SetCellValue(it.ItemCode);
                r.CreateCell(2).SetCellValue(it.DataType);
                r.CreateCell(3).SetCellValue(it.Offset);
                r.CreateCell(4).SetCellValue(it.BitOffset ?? 0);
                r.CreateCell(5).SetCellValue(it.Value ?? "");
                r.CreateCell(6).SetCellValue(it.Unit ?? "");
                r.CreateCell(7).SetCellValue(it.MinValue ?? "");
                r.CreateCell(8).SetCellValue(it.MaxValue ?? "");
                r.CreateCell(9).SetCellValue(it.Remark ?? "");
            }
            using var fs = File.OpenWrite(sfd.FileName);
            wb.Write(fs);
            _logger.Info($"[配方] 导出 Excel: {sfd.FileName}");
            MessageBox.Show("导出成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { MessageBox.Show("导出失败: " + ex.Message); }
    }

    private void btnImport_Click(object sender, EventArgs e)
    {
        if (_currentRecipeId <= 0) { MessageBox.Show("请先选择配方"); return; }
        using var ofd = new OpenFileDialog { Filter = "Excel|*.xlsx;*.xls" };
        if (ofd.ShowDialog() != DialogResult.OK) return;
        try
        {
            IWorkbook wb;
            using (var fs = File.OpenRead(ofd.FileName))
                wb = ofd.FileName.EndsWith(".xls") ? (IWorkbook)new HSSFWorkbook(fs) : new XSSFWorkbook(fs);
            var sheet = wb.GetSheetAt(0);
            var db = SqlSugarContext.Instance.Db;
            int count = 0;
            for (int i = 2; i <= sheet.LastRowNum; i++)
            {
                var row = sheet.GetRow(i);
                if (row == null) continue;
                var item = new RecipeItem
                {
                    RecipeId = _currentRecipeId,
                    ItemName = row.GetCell(0)?.ToString() ?? "",
                    ItemCode = row.GetCell(1)?.ToString() ?? "",
                    DataType = row.GetCell(2)?.ToString() ?? "Float",
                    Offset = (int)(row.GetCell(3)?.NumericCellValue ?? 0),
                    BitOffset = (int?)row.GetCell(4)?.NumericCellValue,
                    Value = row.GetCell(5)?.ToString() ?? "",
                    Unit = row.GetCell(6)?.ToString() ?? "",
                    MinValue = row.GetCell(7)?.ToString() ?? "",
                    MaxValue = row.GetCell(8)?.ToString() ?? "",
                    Remark = row.GetCell(9)?.ToString() ?? "",
                    Sort = i
                };
                db.Insertable(item).ExecuteCommand();
                count++;
            }
            _logger.Info($"[配方] 导入 Excel: {ofd.FileName} 共 {count} 项");
            LoadRecipeItems(_currentRecipeId);
            MessageBox.Show($"导入成功 {count} 项", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { MessageBox.Show("导入失败: " + ex.Message); }
    }

    #endregion
}

/// <summary>
/// 配方明细编辑对话框
/// </summary>
public class RecipeItemEditForm : Form
{
    public RecipeItem Item { get; set; } = new RecipeItem();

    private TextBox txtName, txtCode, txtValue, txtUnit, txtMin, txtMax, txtRemark;
    private ComboBox cmbType;
    private NumericUpDown numOffset, numBit;

    public RecipeItemEditForm()
    {
        Text = "配方参数项";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(380, 360);
        MaximizeBox = false; MinimizeBox = false;

        int y = 15;
        Controls.Add(NewLabel("参数名称:", 15, y));
        Controls.Add(txtName = NewTxt(110, y)); y += 32;
        Controls.Add(NewLabel("参数编码:", 15, y));
        Controls.Add(txtCode = NewTxt(110, y)); y += 32;
        Controls.Add(NewLabel("数据类型:", 15, y));
        cmbType = new ComboBox { Left = 110, Top = y, Width = 245, DropDownStyle = ComboBoxStyle.DropDownList };
        cmbType.Items.AddRange(new object[] { "Bool", "Int16", "UInt16", "Int32", "Float", "Double", "String" });
        Controls.Add(cmbType); y += 32;
        Controls.Add(NewLabel("字节偏移:", 15, y));
        numOffset = new NumericUpDown { Left = 110, Top = y, Width = 80, Maximum = 100000 };
        Controls.Add(numOffset); y += 32;
        Controls.Add(NewLabel("位偏移:", 15, y));
        numBit = new NumericUpDown { Left = 110, Top = y, Width = 80, Maximum = 7 };
        Controls.Add(numBit); y += 32;
        Controls.Add(NewLabel("参数值:", 15, y));
        Controls.Add(txtValue = NewTxt(110, y)); y += 32;
        Controls.Add(NewLabel("单位:", 15, y));
        Controls.Add(txtUnit = NewTxt(110, y)); y += 32;
        Controls.Add(NewLabel("最小/最大:", 15, y));
        Controls.Add(txtMin = NewTxt(110, y, 60));
        Controls.Add(txtMax = NewTxt(180, y, 60)); y += 32;
        Controls.Add(NewLabel("备注:", 15, y));
        Controls.Add(txtRemark = NewTxt(110, y)); y += 35;

        var btnOk = new Button { Text = "确定", Left = 200, Top = y, Width = 75, DialogResult = DialogResult.OK };
        var btnCancel = new Button { Text = "取消", Left = 280, Top = y, Width = 75, DialogResult = DialogResult.Cancel };
        Controls.Add(btnOk); Controls.Add(btnCancel);
        AcceptButton = btnOk; CancelButton = btnCancel;
        btnOk.Click += (s, e) => Save();
        Load += (s, e) => Fill();
    }

    private void Fill()
    {
        txtName.Text = Item.ItemName;
        txtCode.Text = Item.ItemCode;
        if (cmbType.Items.Contains(Item.DataType)) cmbType.SelectedItem = Item.DataType; else cmbType.SelectedIndex = 4;
        numOffset.Value = Item.Offset;
        numBit.Value = Item.BitOffset ?? 0;
        txtValue.Text = Item.Value;
        txtUnit.Text = Item.Unit;
        txtMin.Text = Item.MinValue;
        txtMax.Text = Item.MaxValue;
        txtRemark.Text = Item.Remark;
    }

    private void Save()
    {
        Item.ItemName = txtName.Text.Trim();
        Item.ItemCode = txtCode.Text.Trim();
        Item.DataType = cmbType.SelectedItem?.ToString() ?? "Float";
        Item.Offset = (int)numOffset.Value;
        Item.BitOffset = (int)numBit.Value;
        Item.Value = txtValue.Text;
        Item.Unit = txtUnit.Text;
        Item.MinValue = txtMin.Text;
        Item.MaxValue = txtMax.Text;
        Item.Remark = txtRemark.Text;
    }

    private Label NewLabel(string t, int x, int y) => new() { Text = t, Left = x, Top = y + 3, AutoSize = true };
    private TextBox NewTxt(int x, int y, int w = 245) => new() { Left = x, Top = y, Width = w };
}
