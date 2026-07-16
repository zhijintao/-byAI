using SqlSugar;

namespace WinFormsAI.Entities;

/// <summary>
/// 实时数据表（当前最新状态，单行或多行覆盖）
/// </summary>
[SugarTable("realtime_data")]
public class RealtimeData
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
    public int Id { get; set; }

    /// <summary>点位编码（如 temperature, pressure, speed）</summary>
    [SugarColumn(ColumnName = "tag_code", Length = 80, IsNullable = false)]
    public string TagCode { get; set; }

    /// <summary>点位名称</summary>
    [SugarColumn(ColumnName = "tag_name", Length = 100, IsNullable = true)]
    public string TagName { get; set; }

    /// <summary>PLC 地址</summary>
    [SugarColumn(ColumnName = "address", Length = 80, IsNullable = true)]
    public string Address { get; set; }

    /// <summary>数据类型</summary>
    [SugarColumn(ColumnName = "data_type", Length = 20, IsNullable = true)]
    public string DataType { get; set; }

    /// <summary>当前值</summary>
    [SugarColumn(ColumnName = "value", Length = 200, IsNullable = true)]
    public string Value { get; set; }

    /// <summary>单位</summary>
    [SugarColumn(ColumnName = "unit", Length = 20, IsNullable = true)]
    public string Unit { get; set; }

    /// <summary>更新时间</summary>
    [SugarColumn(ColumnName = "update_time", IsNullable = false)]
    public DateTime UpdateTime { get; set; } = DateTime.Now;
}

/// <summary>
/// 历史数据表（趋势查询）
/// </summary>
[SugarTable("history_data")]
public class HistoryData
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
    public int Id { get; set; }

    /// <summary>点位编码</summary>
    [SugarColumn(ColumnName = "tag_code", Length = 80, IsNullable = false)]
    public string TagCode { get; set; }

    /// <summary>点位名称</summary>
    [SugarColumn(ColumnName = "tag_name", Length = 100, IsNullable = true)]
    public string TagName { get; set; }

    [SugarColumn(ColumnName = "value", Length = 200, IsNullable = true)]
    public string Value { get; set; }

    [SugarColumn(ColumnName = "unit", Length = 20, IsNullable = true)]
    public string Unit { get; set; }

    /// <summary>采集时间</summary>
    [SugarColumn(ColumnName = "record_time", IsNullable = false)]
    public DateTime RecordTime { get; set; }

    /// <summary>采集质量 0=Bad 1=Good</summary>
    [SugarColumn(ColumnName = "quality", IsNullable = true)]
    public int? Quality { get; set; } = 1;
}

/// <summary>
/// 产量统计表（按日汇总）
/// </summary>
[SugarTable("production_daily")]
public class ProductionDaily
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
    public int Id { get; set; }

    [SugarColumn(ColumnName = "record_date", IsNullable = false)]
    public DateTime RecordDate { get; set; }

    [SugarColumn(ColumnName = "line_code", Length = 50, IsNullable = true)]
    public string LineCode { get; set; }

    /// <summary>计划产量</summary>
    [SugarColumn(ColumnName = "plan_count", IsNullable = false)]
    public int PlanCount { get; set; }

    /// <summary>实际产量</summary>
    [SugarColumn(ColumnName = "actual_count", IsNullable = false)]
    public int ActualCount { get; set; }

    /// <summary>合格数</summary>
    [SugarColumn(ColumnName = "qualified_count", IsNullable = false)]
    public int QualifiedCount { get; set; }

    /// <summary>不良数</summary>
    [SugarColumn(ColumnName = "defect_count", IsNullable = false)]
    public int DefectCount { get; set; }

    [SugarColumn(ColumnName = "update_time", IsNullable = false)]
    public DateTime UpdateTime { get; set; } = DateTime.Now;
}
