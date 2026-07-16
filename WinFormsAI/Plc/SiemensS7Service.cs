using System.Diagnostics;
using HslCommunication;
using HslCommunication.Profinet.Siemens;
using WinFormsAI.Common;
using WinFormsAI.DbContext;
using WinFormsAI.Entities;

namespace WinFormsAI.Plc;

/// <summary>
/// 西门子 S7-1200 PLC 通讯服务封装
/// 功能：自动连接、心跳检测、自动重连、批量读写、失败重试、操作日志
/// 支持 DB/M/I/Q/T/C 区
/// </summary>
public sealed class SiemensS7Service : IDisposable
{
    private static readonly NLog.Logger _logger = NLog.LogManager.GetLogger("Plc");

    private readonly SiemensS7Net _plc;
    private readonly System.Threading.Timer _heartbeatTimer;
    private readonly object _lock = new object();

    /// <summary>是否已连接</summary>
    public bool IsConnected { get; private set; }

    /// <summary>连接参数</summary>
    public string Ip { get; }
    public int Port { get; }
    public int Rack { get; }
    public int Slot { get; }

    /// <summary>心跳地址</summary>
    public string HeartbeatAddress { get; set; } = "M0.0";

    /// <summary>心跳间隔(ms)</summary>
    public int HeartbeatIntervalMs { get; set; } = 5000;

    /// <summary>重试次数</summary>
    public int RetryCount { get; set; } = 3;

    /// <summary>自动重连</summary>
    public bool AutoReconnect { get; set; } = true;

    /// <summary>连接状态变更事件</summary>
    public event EventHandler<bool> ConnectionChanged;

    public SiemensS7Service(string ip, int port, int rack, int slot, int timeout = 3000)
    {
        Ip = ip;
        Port = port;
        Rack = rack;
        Slot = slot;

        // S7-1200 使用 S7-1500 也可，统一用 SiemensPLCS.S1200
        _plc = new SiemensS7Net(SiemensPLCS.S1200)
        {
           IpAddress = ip,
            Port = port,
            Rack = (byte)rack,
            Slot = (byte)slot,
            ConnectTimeOut = timeout
        };

        _heartbeatTimer = new System.Threading.Timer(DoHeartbeat, null, Timeout.Infinite, Timeout.Infinite);
    }

    #region 连接管理

    /// <summary>连接 PLC</summary>
    public OperateResult Connect()
    {
        lock (_lock)
        {
            var sw = Stopwatch.StartNew();
            try
            {
                var result = _plc.ConnectServer();
                sw.Stop();

                if (result.IsSuccess)
                {
                    IsConnected = true;
                    _heartbeatTimer.Change(HeartbeatIntervalMs, HeartbeatIntervalMs);
                    LogPlc("Connect", Ip, "Bool", "1", true, null, (int)sw.ElapsedMilliseconds);
                    _logger.Info($"[PLC] 连接成功 {Ip}:{Port} rack={Rack} slot={Slot} 耗时 {sw.ElapsedMilliseconds}ms");
                    ConnectionChanged?.Invoke(this, true);
                }
                else
                {
                    IsConnected = false;
                    LogPlc("Connect", Ip, "Bool", "0", false, result.Message, (int)sw.ElapsedMilliseconds);
                    _logger.Warn($"[PLC] 连接失败 {Ip}:{Port} -> {result.Message}");
                }
                return result;
            }
            catch (Exception ex)
            {
                sw.Stop();
                IsConnected = false;
                LogPlc("Connect", Ip, "Bool", "0", false, ex.Message, (int)sw.ElapsedMilliseconds);
                _logger.Error(ex, $"[PLC] 连接异常 {Ip}:{Port}");
                return new OperateResult(ex.Message);
            }
        }
    }

    /// <summary>断开连接</summary>
    public void Disconnect()
    {
        lock (_lock)
        {
            _heartbeatTimer.Change(Timeout.Infinite, Timeout.Infinite);
            try
            {
                _plc.ConnectClose();
            }
            catch { }
            IsConnected = false;
            _logger.Info($"[PLC] 已断开连接 {Ip}:{Port}");
            ConnectionChanged?.Invoke(this, false);
        }
    }

    /// <summary>心跳检测 + 自动重连</summary>
    private void DoHeartbeat(object state)
    {
        if (!IsConnected)
        {
            if (AutoReconnect)
            {
                _logger.Info("[PLC] 心跳检测：未连接，尝试自动重连...");
                _ = Connect();
            }
            return;
        }

        try
        {
            // 读 M0.0 任意位测试连通性
            var r = _plc.ReadBool(HeartbeatAddress);
            if (!r.IsSuccess)
            {
                _logger.Warn($"[PLC] 心跳失败: {r.Message}");
                IsConnected = false;
                ConnectionChanged?.Invoke(this, false);
            }
        }
        catch (Exception ex)
        {
            _logger.Warn($"[PLC] 心跳异常: {ex.Message}");
            IsConnected = false;
            ConnectionChanged?.Invoke(this, false);
        }
    }

    #endregion

    #region 通用读写（带重试）

    /// <summary>带重试的读取操作</summary>
    private OperateResult<T> ReadWithRetry<T>(Func<OperateResult<T>> readFunc, string address, string dataType)
    {
        var sw = Stopwatch.StartNew();
        Exception lastErr = null;
        for (int i = 0; i <= RetryCount; i++)
        {
            try
            {
                var r = readFunc();
                if (r.IsSuccess)
                {
                    sw.Stop();
                    LogPlc("Read", address, dataType, r.Content?.ToString() ?? "", true, null, (int)sw.ElapsedMilliseconds);
                    return r;
                }
                lastErr = new Exception(r.Message);
                _logger.Warn($"[PLC] 读取 {address} 第 {i + 1} 次失败: {r.Message}");
                // 若未连接，触发重连
                if (!IsConnected && AutoReconnect)
                {
                    var conn = Connect();
                    if (!conn.IsSuccess) break;
                }
            }
            catch (Exception ex)
            {
                lastErr = ex;
                _logger.Warn($"[PLC] 读取 {address} 第 {i + 1} 次异常: {ex.Message}");
            }
            System.Threading.Thread.Sleep(50);
        }

        sw.Stop();
        string err = lastErr?.Message ?? "未知错误";
        LogPlc("Read", address, dataType, "", false, err, (int)sw.ElapsedMilliseconds);
        return new OperateResult<T>(err);
    }

    /// <summary>带重试的写入操作</summary>
    private OperateResult WriteWithRetry(Func<OperateResult> writeFunc, string address, string dataType, string value)
    {
        var sw = Stopwatch.StartNew();
        Exception lastErr = null;
        for (int i = 0; i <= RetryCount; i++)
        {
            try
            {
                var r = writeFunc();
                if (r.IsSuccess)
                {
                    sw.Stop();
                    LogPlc("Write", address, dataType, value, true, null, (int)sw.ElapsedMilliseconds);
                    return r;
                }
                lastErr = new Exception(r.Message);
                _logger.Warn($"[PLC] 写入 {address} 第 {i + 1} 次失败: {r.Message}");
                if (!IsConnected && AutoReconnect)
                {
                    var conn = Connect();
                    if (!conn.IsSuccess) break;
                }
            }
            catch (Exception ex)
            {
                lastErr = ex;
                _logger.Warn($"[PLC] 写入 {address} 第 {i + 1} 次异常: {ex.Message}");
            }
            System.Threading.Thread.Sleep(50);
        }

        sw.Stop();
        string err = lastErr?.Message ?? "未知错误";
        LogPlc("Write", address, dataType, value, false, err, (int)sw.ElapsedMilliseconds);
        return new OperateResult(err);
    }

    #endregion

    #region 具体读写方法

    public OperateResult<bool> ReadBool(string address) =>
        ReadWithRetry(() => _plc.ReadBool(address), address, "Bool");

    public OperateResult<short> ReadInt16(string address) =>
        ReadWithRetry(() => _plc.ReadInt16(address), address, "Int16");

    public OperateResult<ushort> ReadUInt16(string address) =>
        ReadWithRetry(() => _plc.ReadUInt16(address), address, "UInt16");

    public OperateResult<int> ReadInt32(string address) =>
        ReadWithRetry(() => _plc.ReadInt32(address), address, "Int32");

    public OperateResult<uint> ReadUInt32(string address) =>
        ReadWithRetry(() => _plc.ReadUInt32(address), address, "UInt32");

    public OperateResult<float> ReadFloat(string address) =>
        ReadWithRetry(() => _plc.ReadFloat(address), address, "Float");

    public OperateResult<double> ReadDouble(string address) =>
        ReadWithRetry(() => _plc.ReadDouble(address), address, "Double");

    public OperateResult<string> ReadString(string address, ushort length) =>
        ReadWithRetry(() => _plc.ReadString(address, length), address, "String");

    /// <summary>读 DB 块原始字节（批量）</summary>
    public OperateResult<byte[]> ReadBytes(string address, ushort length)
    {
        return ReadWithRetry(() =>
        {
            // HslCommunication 支持 DB1.DBX0.0 形式，批量读取用 Read(address, length)
            return _plc.Read(address, length);
        }, address, $"Bytes[{length}]");
    }

    public OperateResult WriteBool(string address, bool value) =>
        WriteWithRetry(() => _plc.Write(address, value), address, "Bool", value.ToString());

    public OperateResult WriteInt16(string address, short value) =>
        WriteWithRetry(() => _plc.Write(address, value), address, "Int16", value.ToString());

    public OperateResult WriteUInt16(string address, ushort value) =>
        WriteWithRetry(() => _plc.Write(address, value), address, "UInt16", value.ToString());

    public OperateResult WriteInt32(string address, int value) =>
        WriteWithRetry(() => _plc.Write(address, value), address, "Int32", value.ToString());

    public OperateResult WriteFloat(string address, float value) =>
        WriteWithRetry(() => _plc.Write(address, value), address, "Float", value.ToString());

    public OperateResult WriteDouble(string address, double value) =>
        WriteWithRetry(() => _plc.Write(address, value), address, "Double", value.ToString());

    public OperateResult WriteString(string address, string value) =>
        WriteWithRetry(() => _plc.Write(address, value), address, "String", value);

    /// <summary>批量写入字节到指定地址（用于配方下发）</summary>
    public OperateResult WriteBytes(string address, byte[] data)
    {
        return WriteWithRetry(() => _plc.Write(address, data), address, $"Bytes[{data.Length}]", BitConverter.ToString(data));
    }

    #endregion

    #region 批量读写 DB 块

    /// <summary>
    /// 批量读取 DB 块数据（一次读取多个不同类型的变量，提升效率）
    /// 使用 HslCommunication 的 Read 数组方式实现
    /// </summary>
    /// <param name="dbBlock">DB 块号，如 1</param>
    /// <param name="startByte">起始字节</param>
    /// <param name="length">读取字节数</param>
    public OperateResult<byte[]> ReadDbBlock(int dbBlock, int startByte, ushort length)
    {
        string address = $"DB{dbBlock}.DBB{startByte}";
        return ReadBytes(address, length);
    }

    /// <summary>
    /// 批量写入配方到 DB 块
    /// 根据配方项数据类型按字节偏移组装字节数组后一次写入
    /// </summary>
    /// <param name="dbBlock">DB 块号</param>
    /// <param name="startByte">起始字节</param>
    /// <param name="totalLength">总字节数</param>
    /// <param name="items">配方项列表</param>
    public OperateResult DownloadRecipeToPlc(int dbBlock, int startByte, int totalLength, List<RecipeItem> items)
    {
        _logger.Info($"[PLC] 开始下发配方到 DB{dbBlock} 起始字节 {startByte}，共 {items.Count} 项，{totalLength} 字节");

        // 准备字节数组
        byte[] buffer = new byte[totalLength];

        foreach (var item in items)
        {
            int offset = item.Offset - startByte;
            if (offset < 0 || offset >= totalLength) continue;

            try
            {
                switch (item.DataType)
                {
                    case "Bool":
                        if (bool.TryParse(item.Value, out bool b))
                        {
                            int bitIdx = item.BitOffset ?? 0;
                            if (offset < buffer.Length)
                            {
                                if (b) buffer[offset] |= (byte)(1 << bitIdx);
                                else buffer[offset] &= (byte)~(1 << bitIdx);
                            }
                        }
                        break;
                    case "Int16":
                        if (short.TryParse(item.Value, out short i16))
                        {
                            var bytes = BitConverter.GetBytes(i16);
                            if (offset + 2 <= buffer.Length) Array.Copy(bytes, 0, buffer, offset, 2);
                        }
                        break;
                    case "UInt16":
                        if (ushort.TryParse(item.Value, out ushort u16))
                        {
                            var bytes = BitConverter.GetBytes(u16);
                            if (offset + 2 <= buffer.Length) Array.Copy(bytes, 0, buffer, offset, 2);
                        }
                        break;
                    case "Int32":
                        if (int.TryParse(item.Value, out int i32))
                        {
                            var bytes = BitConverter.GetBytes(i32);
                            if (offset + 4 <= buffer.Length) Array.Copy(bytes, 0, buffer, offset, 4);
                        }
                        break;
                    case "Float":
                        if (float.TryParse(item.Value, out float f))
                        {
                            var bytes = BitConverter.GetBytes(f);
                            if (offset + 4 <= buffer.Length) Array.Copy(bytes, 0, buffer, offset, 4);
                        }
                        break;
                    case "Double":
                        if (double.TryParse(item.Value, out double d))
                        {
                            var bytes = BitConverter.GetBytes(d);
                            if (offset + 8 <= buffer.Length) Array.Copy(bytes, 0, buffer, offset, 8);
                        }
                        break;
                    case "String":
                        if (!string.IsNullOrEmpty(item.Value))
                        {
                            var bytes = System.Text.Encoding.UTF8.GetBytes(item.Value);
                            int copyLen = Math.Min(bytes.Length, totalLength - offset);
                            Array.Copy(bytes, 0, buffer, offset, copyLen);
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"[PLC] 配方项 {item.ItemCode} 字节组装异常: {ex.Message}");
            }
        }

        string addr = $"DB{dbBlock}.DBB{startByte}";
        return WriteBytes(addr, buffer);
    }

    #endregion

    #region 日志

    /// <summary>记录 PLC 操作日志到数据库</summary>
    private void LogPlc(string op, string addr, string dataType, string value, bool ok, string err, int costMs)
    {
        try
        {
            var log = new PlcCommLog
            {
                LogTime = DateTime.Now,
                Operation = op,
                Address = addr,
                DataType = dataType,
                Value = value,
                Result = ok ? "成功" : "失败",
                ErrorMsg = err,
                CostMs = costMs,
                Operator = Global.CurrentUser?.UserName ?? "system"
            };

            // NLog 同时记录
            if (ok) _logger.Info($"[PLC] {op} {addr}({dataType})={value} 成功 {costMs}ms");
            else _logger.Error($"[PLC] {op} {addr}({dataType})={value} 失败 {err} {costMs}ms");

            // 写库（异步，避免影响通讯）
            Task.Run(() =>
            {
                try
                {
                    using var db = SqlSugarContext.Instance.NewClient();
                    db.Insertable(log).ExecuteCommand();
                }
                catch (Exception ex)
                {
                    _logger.Warn($"[PLC] 日志写入库失败: {ex.Message}");
                }
            });
        }
        catch { }
    }

    #endregion

    public void Dispose()
    {
        try
        {
            _heartbeatTimer?.Dispose();
            _plc?.ConnectClose();
        }
        catch { }
    }
}
