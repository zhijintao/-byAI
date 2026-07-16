using SqlSugar;

namespace WinFormsAI.Entities;

/// <summary>
/// 配方主表
/// </summary>
[SugarTable("recipe")]
public class Recipe
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
    public int Id { get; set; }

    /// <summary>配方编码（唯一）</summary>
    [SugarColumn(ColumnName = "recipe_code", Length = 50, IsNullable = false)]
    public string RecipeCode { get; set; }

    /// <summary>配方名称</summary>
    [SugarColumn(ColumnName = "recipe_name", Length = 100, IsNullable = false)]
    public string RecipeName { get; set; }

    /// <summary>产品类型</summary>
    [SugarColumn(ColumnName = "product_type", Length = 50, IsNullable = true)]
    public string ProductType { get; set; }

    /// <summary>版本号</summary>
    [SugarColumn(ColumnName = "version", Length = 20, IsNullable = true)]
    public string Version { get; set; }

    /// <summary>下发目标 DB 块号</summary>
    [SugarColumn(ColumnName = "db_block", IsNullable = false)]
    public int DbBlock { get; set; } = 1;

    /// <summary>下发起始字节</summary>
    [SugarColumn(ColumnName = "start_byte", IsNullable = false)]
    public int StartByte { get; set; } = 0;

    /// <summary>0 禁用 1 启用</summary>
    [SugarColumn(ColumnName = "status", IsNullable = false)]
    public int Status { get; set; } = 1;

    [SugarColumn(ColumnName = "create_by", Length = 50, IsNullable = true)]
    public string CreateBy { get; set; }

    [SugarColumn(ColumnName = "create_time", IsNullable = false)]
    public DateTime CreateTime { get; set; } = DateTime.Now;

    [SugarColumn(ColumnName = "update_time", IsNullable = true)]
    public DateTime? UpdateTime { get; set; }

    [SugarColumn(ColumnName = "remark", Length = 500, IsNullable = true)]
    public string Remark { get; set; }
}

/// <summary>
/// 配方明细项表（参数列表）
/// </summary>
[SugarTable("recipe_item")]
public class RecipeItem
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
    public int Id { get; set; }

    [SugarColumn(ColumnName = "recipe_id", IsNullable = false)]
    public int RecipeId { get; set; }

    /// <summary>参数名称</summary>
    [SugarColumn(ColumnName = "item_name", Length = 80, IsNullable = false)]
    public string ItemName { get; set; }

    /// <summary>参数编码</summary>
    [SugarColumn(ColumnName = "item_code", Length = 80, IsNullable = false)]
    public string ItemCode { get; set; }

    /// <summary>数据类型：Bool/Int16/UInt16/Int32/Float/Double/String</summary>
    [SugarColumn(ColumnName = "data_type", Length = 20, IsNullable = false)]
    public string DataType { get; set; }

    /// <summary>PLC 偏移字节（相对起始字节）</summary>
    [SugarColumn(ColumnName = "offset", IsNullable = false)]
    public int Offset { get; set; }

    /// <summary>位偏移（仅 Bool 类型）</summary>
    [SugarColumn(ColumnName = "bit_offset", IsNullable = true)]
    public int? BitOffset { get; set; }

    /// <summary>参数值（字符串存储，下发时按类型转换）</summary>
    [SugarColumn(ColumnName = "value", Length = 200, IsNullable = true)]
    public string Value { get; set; }

    /// <summary>单位</summary>
    [SugarColumn(ColumnName = "unit", Length = 20, IsNullable = true)]
    public string Unit { get; set; }

    /// <summary>最小值</summary>
    [SugarColumn(ColumnName = "min_value", Length = 50, IsNullable = true)]
    public string MinValue { get; set; }

    /// <summary>最大值</summary>
    [SugarColumn(ColumnName = "max_value", Length = 50, IsNullable = true)]
    public string MaxValue { get; set; }

    [SugarColumn(ColumnName = "sort", IsNullable = false)]
    public int Sort { get; set; }

    [SugarColumn(ColumnName = "remark", Length = 200, IsNullable = true)]
    public string Remark { get; set; }
}
