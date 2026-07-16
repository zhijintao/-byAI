using SqlSugar;

namespace WinFormsAI.Entities;

/// <summary>
/// 报警定义表（阈值规则）
/// </summary>
[SugarTable("alarm_definition")]
public class AlarmDefinition
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
    public int Id { get; set; }

    /// <summary>报警编码（唯一）</summary>
    [SugarColumn(ColumnName = "alarm_code", Length = 50, IsNullable = false)]
    public string AlarmCode { get; set; }

    /// <summary>报警描述</summary>
    [SugarColumn(ColumnName = "alarm_desc", Length = 200, IsNullable = false)]
    public string AlarmDesc { get; set; }

    /// <summary>关联点位</summary>
    [SugarColumn(ColumnName = "tag_code", Length = 80, IsNullable = true)]
    public string TagCode { get; set; }

    /// <summary>PLC 报警地址（如 M10.0）</summary>
    [SugarColumn(ColumnName = "address", Length = 80, IsNullable = true)]
    public string Address { get; set; }

    /// <summary>等级：1 低 2 中 3 高</summary>
    [SugarColumn(ColumnName = "level", IsNullable = false)]
    public int Level { get; set; } = 1;

    /// <summary>0 禁用 1 启用</summary>
    [SugarColumn(ColumnName = "status", IsNullable = false)]
    public int Status { get; set; } = 1;
}

/// <summary>
/// 报警记录表（实时 + 历史，通过 IsAck 字段区分）
/// </summary>
[SugarTable("alarm_record")]
public class AlarmRecord
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
    public int Id { get; set; }

    [SugarColumn(ColumnName = "alarm_code", Length = 50, IsNullable = false)]
    public string AlarmCode { get; set; }

    [SugarColumn(ColumnName = "alarm_desc", Length = 200, IsNullable = true)]
    public string AlarmDesc { get; set; }

    /// <summary>当前值</summary>
    [SugarColumn(ColumnName = "current_value", Length = 100, IsNullable = true)]
    public string CurrentValue { get; set; }

    /// <summary>等级</summary>
    [SugarColumn(ColumnName = "level", IsNullable = false)]
    public int Level { get; set; } = 1;

    /// <summary>触发时间</summary>
    [SugarColumn(ColumnName = "trigger_time", IsNullable = false)]
    public DateTime TriggerTime { get; set; } = DateTime.Now;

    /// <summary>确认时间</summary>
    [SugarColumn(ColumnName = "ack_time", IsNullable = true)]
    public DateTime? AckTime { get; set; }

    /// <summary>确认人</summary>
    [SugarColumn(ColumnName = "ack_by", Length = 50, IsNullable = true)]
    public string AckBy { get; set; }

    /// <summary>恢复时间</summary>
    [SugarColumn(ColumnName = "recover_time", IsNullable = true)]
    public DateTime? RecoverTime { get; set; }

    /// <summary>状态：0 未确认 1 已确认 2 已恢复</summary>
    [SugarColumn(ColumnName = "state", IsNullable = false)]
    public int State { get; set; } = 0;

    /// <summary>备注</summary>
    [SugarColumn(ColumnName = "remark", Length = 500, IsNullable = true)]
    public string Remark { get; set; }
}
