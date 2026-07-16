using SqlSugar;

namespace WinFormsAI.Entities;

/// <summary>
/// 操作日志表（NLog 同时写入此表）
/// </summary>
[SugarTable("sys_operation_log")]
public class SysOperationLog
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
    public int Id { get; set; }

    [SugarColumn(ColumnName = "log_time", IsNullable = false)]
    public DateTime LogTime { get; set; }

    [SugarColumn(ColumnName = "log_level", Length = 20, IsNullable = false)]
    public string LogLevel { get; set; }

    [SugarColumn(ColumnName = "logger", Length = 200, IsNullable = true)]
    public string Logger { get; set; }

    [SugarColumn(ColumnName = "message", ColumnDataType = "TEXT", IsNullable = true)]
    public string Message { get; set; }

    [SugarColumn(ColumnName = "exception", ColumnDataType = "TEXT", IsNullable = true)]
    public string Exception { get; set; }

    [SugarColumn(ColumnName = "operator", Length = 50, IsNullable = true)]
    public string Operator { get; set; }

    [SugarColumn(ColumnName = "source", Length = 500, IsNullable = true)]
    public string Source { get; set; }

    [SugarColumn(ColumnName = "thread_id", IsNullable = true)]
    public int? ThreadId { get; set; }
}

/// <summary>
/// 异常日志表
/// </summary>
[SugarTable("sys_exception_log")]
public class SysExceptionLog
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
    public int Id { get; set; }

    [SugarColumn(ColumnName = "log_time", IsNullable = false)]
    public DateTime LogTime { get; set; }

    [SugarColumn(ColumnName = "module", Length = 100, IsNullable = true)]
    public string Module { get; set; }

    [SugarColumn(ColumnName = "message", ColumnDataType = "TEXT", IsNullable = true)]
    public string Message { get; set; }

    [SugarColumn(ColumnName = "stack_trace", ColumnDataType = "TEXT", IsNullable = true)]
    public string StackTrace { get; set; }

    [SugarColumn(ColumnName = "operator", Length = 50, IsNullable = true)]
    public string Operator { get; set; }
}

/// <summary>
/// PLC 通讯日志表
/// </summary>
[SugarTable("plc_comm_log")]
public class PlcCommLog
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
    public int Id { get; set; }

    [SugarColumn(ColumnName = "log_time", IsNullable = false)]
    public DateTime LogTime { get; set; }

    /// <summary>读/写</summary>
    [SugarColumn(ColumnName = "operation", Length = 20, IsNullable = false)]
    public string Operation { get; set; }

    /// <summary>地址 DB1.DBX0.0 / M0.0 / I0.0</summary>
    [SugarColumn(ColumnName = "address", Length = 80, IsNullable = false)]
    public string Address { get; set; }

    [SugarColumn(ColumnName = "data_type", Length = 30, IsNullable = true)]
    public string DataType { get; set; }

    [SugarColumn(ColumnName = "value", Length = 500, IsNullable = true)]
    public string Value { get; set; }

    /// <summary>成功/失败</summary>
    [SugarColumn(ColumnName = "result", Length = 20, IsNullable = false)]
    public string Result { get; set; }

    [SugarColumn(ColumnName = "error_msg", Length = 500, IsNullable = true)]
    public string ErrorMsg { get; set; }

    /// <summary>耗时(ms)</summary>
    [SugarColumn(ColumnName = "cost_ms", IsNullable = true)]
    public int? CostMs { get; set; }

    [SugarColumn(ColumnName = "operator", Length = 50, IsNullable = true)]
    public string Operator { get; set; }
}
