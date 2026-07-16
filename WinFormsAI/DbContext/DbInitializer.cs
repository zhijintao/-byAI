using SqlSugar;
using WinFormsAI.Entities;
using WinFormsAI.Common;

namespace WinFormsAI.DbContext;

/// <summary>
/// 数据库初始化器
/// 启动时自动建库、建表、插入种子数据
/// </summary>
public static class DbInitializer
{
    private static readonly NLog.Logger _logger = NLog.LogManager.GetLogger("Operation");

    /// <summary>所有需要自动建表的实体类型</summary>
    private static readonly Type[] EntityTypes =
    {
        typeof(SysUser),
        typeof(SysRole),
        typeof(SysPermission),
        typeof(SysRolePermission),
        typeof(SysOperationLog),
        typeof(SysExceptionLog),
        typeof(PlcCommLog),
        typeof(Recipe),
        typeof(RecipeItem),
        typeof(RealtimeData),
        typeof(HistoryData),
        typeof(ProductionDaily),
        typeof(AlarmDefinition),
        typeof(AlarmRecord)
    };

    /// <summary>
    /// 初始化数据库
    /// </summary>
    public static bool Initialize(string connectionString, bool autoCreateTable = true)
    {
        try
        {
            // 第一步：先连接 MySQL 服务器（不指定库名），创建数据库
            CreateDatabaseIfNotExists(connectionString);

            // 第二步：初始化 SqlSugar 上下文
            SqlSugarContext.Instance.Init(connectionString, false);
            var db = SqlSugarContext.Instance.Db;

            // 第三步：自动建表
            if (autoCreateTable)
            {
                foreach (var type in EntityTypes)
                {
                    db.CodeFirst.InitTables(type);
                    _logger.Info($"[DB] 表已就绪: {type.Name}");
                }
            }

            // 第四步：插入种子数据
            SeedData(db);

            _logger.Info("[DB] 数据库初始化完成。");
            return true;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "[DB] 数据库初始化失败");
            return false;
        }
    }

    /// <summary>
    /// 在 MySQL 服务器上创建目标数据库（若不存在）
    /// </summary>
    private static void CreateDatabaseIfNotExists(string connectionString)
    {
        // 解析连接串中的库名
        var builder = new MySqlConnector.MySqlConnectionStringBuilder(connectionString);
        string dbName = builder.Database;

        // 用不带库名的连接串执行 CREATE DATABASE
        builder.Database = null;
        using var conn = new MySqlConnector.MySqlConnection(builder.ConnectionString);
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = $"CREATE DATABASE IF NOT EXISTS `{dbName}` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;";
        cmd.ExecuteNonQuery();

        _logger.Info($"[DB] 确认数据库存在: {dbName}");
    }

    /// <summary>
    /// 种子数据：默认角色、权限、管理员账号
    /// </summary>
    private static void SeedData(SqlSugarClient db)
    {
        // 1. 默认角色
        if (!db.Queryable<SysRole>().Any())
        {
            var roles = new List<SysRole>
            {
                new SysRole { RoleCode = "Admin",    RoleName = "管理员", Sort = 1, Remark = "系统超级管理员，全部权限" },
                new SysRole { RoleCode = "Engineer", RoleName = "工程师", Sort = 2, Remark = "工程配置权限" },
                new SysRole { RoleCode = "Operator", RoleName = "操作员", Sort = 3, Remark = "仅基础操作权限" }
            };
            db.Insertable(roles).ExecuteCommand();
            _logger.Info("[DB] 种子数据：3 个角色已插入。");
        }

        // 2. 默认权限
        if (!db.Queryable<SysPermission>().Any())
        {
            var perms = new List<SysPermission>
            {
                // 菜单权限
                new SysPermission { PermCode = "menu_dashboard",     PermName = "大屏看板",    PermType = 1, Sort = 1 },
                new SysPermission { PermCode = "menu_realtime",      PermName = "实时趋势",    PermType = 1, Sort = 2 },
                new SysPermission { PermCode = "menu_history",       PermName = "历史查询",    PermType = 1, Sort = 3 },
                new SysPermission { PermCode = "menu_recipe",        PermName = "配方管理",    PermType = 1, Sort = 4 },
                new SysPermission { PermCode = "menu_alarm",         PermName = "报警管理",    PermType = 1, Sort = 5 },
                new SysPermission { PermCode = "menu_user",          PermName = "用户管理",    PermType = 1, Sort = 6 },
                new SysPermission { PermCode = "menu_settings",      PermName = "系统设置",    PermType = 1, Sort = 7 },
                // 按钮权限
                new SysPermission { PermCode = "btn_recipe_download", PermName = "配方下发",   PermType = 2, Sort = 10 },
                new SysPermission { PermCode = "btn_recipe_import",   PermName = "配方导入",   PermType = 2, Sort = 11 },
                new SysPermission { PermCode = "btn_recipe_export",   PermName = "配方导出",   PermType = 2, Sort = 12 },
                new SysPermission { PermCode = "btn_user_manage",     PermName = "用户增删改", PermType = 2, Sort = 13 },
                new SysPermission { PermCode = "btn_alarm_ack",       PermName = "报警确认",   PermType = 2, Sort = 14 },
                new SysPermission { PermCode = "btn_alarm_manage",    PermName = "报警管理",   PermType = 2, Sort = 15 },
                new SysPermission { PermCode = "btn_settings_save",   PermName = "保存设置",   PermType = 2, Sort = 16 }
            };
            db.Insertable(perms).ExecuteCommand();
            _logger.Info("[DB] 种子数据：权限项已插入。");
        }

        // 3. 角色-权限映射（管理员拥有全部，工程师除用户管理外，操作员仅查看）
        if (!db.Queryable<SysRolePermission>().Any())
        {
            var allPerms = db.Queryable<SysPermission>().ToList();
            var adminRoleId = db.Queryable<SysRole>().First(r => r.RoleCode == "Admin").Id;
            var engineerRoleId = db.Queryable<SysRole>().First(r => r.RoleCode == "Engineer").Id;
            var operatorRoleId = db.Queryable<SysRole>().First(r => r.RoleCode == "Operator").Id;

            var rpList = new List<SysRolePermission>();

            // 管理员：全部
            foreach (var p in allPerms)
                rpList.Add(new SysRolePermission { RoleId = adminRoleId, PermissionId = p.Id });

            // 工程师：除用户管理外
            foreach (var p in allPerms)
            {
                if (p.PermCode == "menu_user" || p.PermCode == "btn_user_manage") continue;
                rpList.Add(new SysRolePermission { RoleId = engineerRoleId, PermissionId = p.Id });
            }

            // 操作员：看板/趋势/历史/报警查看
            var operatorCodes = new[] { "menu_dashboard", "menu_realtime", "menu_history", "menu_alarm" };
            foreach (var p in allPerms.Where(x => operatorCodes.Contains(x.PermCode)))
                rpList.Add(new SysRolePermission { RoleId = operatorRoleId, PermissionId = p.Id });

            db.Insertable(rpList).ExecuteCommand();
            _logger.Info("[DB] 种子数据：角色权限映射已插入。");
        }

        // 4. 默认管理员 admin/123456
        if (!db.Queryable<SysUser>().Any(u => u.UserName == "admin"))
        {
            var adminRole = db.Queryable<SysRole>().First(r => r.RoleCode == "Admin");
            string salt = SecurityHelper.GenerateSalt();
            string hashed = SecurityHelper.HashPassword("123456", salt);

            db.Insertable(new SysUser
            {
                UserName = "admin",
                Password = hashed,
                Salt = salt,
                RealName = "系统管理员",
                RoleId = adminRole.Id,
                Phone = "13800000000",
                Email = "admin@industrial.local",
                Status = 1,
                CreateTime = DateTime.Now,
                Remark = "默认超级管理员（admin/123456）"
            }).ExecuteCommand();

            _logger.Info("[DB] 种子数据：默认管理员 admin/123456 已创建。");
        }

        // 5. 默认报警定义示例
        if (!db.Queryable<AlarmDefinition>().Any())
        {
            db.Insertable(new List<AlarmDefinition>
            {
                new AlarmDefinition { AlarmCode = "TEMP_HIGH",    AlarmDesc = "温度过高报警", TagCode = "temperature", Address = "M10.0", Level = 3 },
                new AlarmDefinition { AlarmCode = "PRESS_LOW",    AlarmDesc = "压力过低报警", TagCode = "pressure",    Address = "M10.1", Level = 2 },
                new AlarmDefinition { AlarmCode = "MOTOR_FAULT",  AlarmDesc = "电机故障报警", TagCode = "motor_status", Address = "M10.2", Level = 3 },
                new AlarmDefinition { AlarmCode = "EMERGENCY",    AlarmDesc = "急停按下",     TagCode = "estop",       Address = "M10.3", Level = 3 }
            }).ExecuteCommand();
            _logger.Info("[DB] 种子数据：默认报警定义已插入。");
        }

        // 6. 实时点位示例
        if (!db.Queryable<RealtimeData>().Any())
        {
            db.Insertable(new List<RealtimeData>
            {
                new RealtimeData { TagCode = "temperature", TagName = "温度", Address = "DB1.DBD0",  DataType = "Float",  Unit = "℃",  Value = "0" },
                new RealtimeData { TagCode = "pressure",    TagName = "压力", Address = "DB1.DBD4",  DataType = "Float",  Unit = "MPa",Value = "0" },
                new RealtimeData { TagCode = "speed",       TagName = "转速", Address = "DB1.DBW8",  DataType = "Int16",  Unit = "rpm",Value = "0" },
                new RealtimeData { TagCode = "count",       TagName = "产量", Address = "DB1.DBD10", DataType = "Int32",  Unit = "个", Value = "0" },
                new RealtimeData { TagCode = "motor_status",TagName = "电机状态", Address = "M10.2",  DataType = "Bool",   Unit = "",   Value = "0" }
            }).ExecuteCommand();
            _logger.Info("[DB] 种子数据：实时点位已插入。");
        }

        // 7. 产量统计示例
        if (!db.Queryable<ProductionDaily>().Any())
        {
            db.Insertable(new ProductionDaily
            {
                RecordDate = DateTime.Today,
                LineCode = "L01",
                PlanCount = 10000,
                ActualCount = 0,
                QualifiedCount = 0,
                DefectCount = 0
            }).ExecuteCommand();
        }

        // 8. 模拟报警记录（用于大屏看板展示）
        if (!db.Queryable<AlarmRecord>().Any())
        {
            var now = DateTime.Now;
            db.Insertable(new List<AlarmRecord>
            {
                new AlarmRecord { AlarmCode = "TEMP_HIGH", AlarmDesc = "温度过高报警", CurrentValue = "78.5", Level = 3, TriggerTime = now.AddMinutes(-5), State = 0 },
                new AlarmRecord { AlarmCode = "PRESS_LOW", AlarmDesc = "压力过低报警", CurrentValue = "0.8", Level = 2, TriggerTime = now.AddMinutes(-12), State = 1, AckTime = now.AddMinutes(-10), AckBy = "admin" },
                new AlarmRecord { AlarmCode = "MOTOR_FAULT", AlarmDesc = "电机故障报警", CurrentValue = "0", Level = 3, TriggerTime = now.AddMinutes(-25), State = 2, AckTime = now.AddMinutes(-23), AckBy = "admin", RecoverTime = now.AddMinutes(-15) },
                new AlarmRecord { AlarmCode = "EMERGENCY", AlarmDesc = "急停按下", CurrentValue = "1", Level = 3, TriggerTime = now.AddMinutes(-35), State = 2, AckTime = now.AddMinutes(-34), AckBy = "admin", RecoverTime = now.AddMinutes(-30) },
                new AlarmRecord { AlarmCode = "TEMP_HIGH", AlarmDesc = "温度过高报警", CurrentValue = "82.3", Level = 3, TriggerTime = now.AddMinutes(-45), State = 1, AckTime = now.AddMinutes(-40), AckBy = "engineer" }
            }).ExecuteCommand();
            _logger.Info("[DB] 种子数据：模拟报警记录已插入。");
        }

        // 9. 模拟配方数据
        if (!db.Queryable<Recipe>().Any())
        {
            // 插入配方主表（逐个插入以获取 ID）
            int recipeAId = db.Insertable(new Recipe { RecipeCode = "RECIPE_A001", RecipeName = "标准工艺配方A", ProductType = "产品A", Version = "V1.0", DbBlock = 1, StartByte = 0, Status = 1, CreateBy = "admin", CreateTime = DateTime.Now, Remark = "标准产品A的生产工艺参数" }).ExecuteReturnIdentity();
            int recipeBId = db.Insertable(new Recipe { RecipeCode = "RECIPE_B001", RecipeName = "标准工艺配方B", ProductType = "产品B", Version = "V1.0", DbBlock = 1, StartByte = 100, Status = 1, CreateBy = "admin", CreateTime = DateTime.Now, Remark = "标准产品B的生产工艺参数" }).ExecuteReturnIdentity();
            int recipeA2Id = db.Insertable(new Recipe { RecipeCode = "RECIPE_A002", RecipeName = "高速工艺配方A", ProductType = "产品A", Version = "V2.0", DbBlock = 1, StartByte = 200, Status = 1, CreateBy = "admin", CreateTime = DateTime.Now, Remark = "高速模式下产品A的工艺参数" }).ExecuteReturnIdentity();

            // 插入配方明细项
            var items = new List<RecipeItem>();
            
            // 配方A001 明细
            items.Add(new RecipeItem { RecipeId = recipeAId, ItemName = "设定温度", ItemCode = "SET_TEMP", DataType = "Float", Offset = 0, Value = "65.0", Unit = "℃", MinValue = "40", MaxValue = "80", Sort = 1 });
            items.Add(new RecipeItem { RecipeId = recipeAId, ItemName = "设定压力", ItemCode = "SET_PRESS", DataType = "Float", Offset = 4, Value = "1.5", Unit = "MPa", MinValue = "0.5", MaxValue = "2.5", Sort = 2 });
            items.Add(new RecipeItem { RecipeId = recipeAId, ItemName = "运行速度", ItemCode = "SET_SPEED", DataType = "Int16", Offset = 8, Value = "1200", Unit = "rpm", MinValue = "500", MaxValue = "2000", Sort = 3 });
            items.Add(new RecipeItem { RecipeId = recipeAId, ItemName = "加热功率", ItemCode = "HEAT_PWR", DataType = "Int32", Offset = 10, Value = "1500", Unit = "W", MinValue = "500", MaxValue = "3000", Sort = 4 });
            items.Add(new RecipeItem { RecipeId = recipeAId, ItemName = "保温时间", ItemCode = "HOLD_TIME", DataType = "Int32", Offset = 14, Value = "300", Unit = "s", MinValue = "60", MaxValue = "600", Sort = 5 });
            items.Add(new RecipeItem { RecipeId = recipeAId, ItemName = "冷却开关", ItemCode = "COOL_ON", DataType = "Bool", Offset = 18, BitOffset = 0, Value = "true", Sort = 6 });
            
            // 配方B001 明细
            items.Add(new RecipeItem { RecipeId = recipeBId, ItemName = "设定温度", ItemCode = "SET_TEMP", DataType = "Float", Offset = 100, Value = "72.0", Unit = "℃", MinValue = "50", MaxValue = "90", Sort = 1 });
            items.Add(new RecipeItem { RecipeId = recipeBId, ItemName = "设定压力", ItemCode = "SET_PRESS", DataType = "Float", Offset = 104, Value = "1.8", Unit = "MPa", MinValue = "0.8", MaxValue = "3.0", Sort = 2 });
            items.Add(new RecipeItem { RecipeId = recipeBId, ItemName = "运行速度", ItemCode = "SET_SPEED", DataType = "Int16", Offset = 108, Value = "1500", Unit = "rpm", MinValue = "800", MaxValue = "2500", Sort = 3 });
            items.Add(new RecipeItem { RecipeId = recipeBId, ItemName = "搅拌速度", ItemCode = "STIR_SPEED", DataType = "Int16", Offset = 110, Value = "800", Unit = "rpm", MinValue = "300", MaxValue = "1200", Sort = 4 });
            items.Add(new RecipeItem { RecipeId = recipeBId, ItemName = "反应时间", ItemCode = "REACT_TIME", DataType = "Int32", Offset = 112, Value = "600", Unit = "s", MinValue = "120", MaxValue = "1200", Sort = 5 });
            
            // 配方A002 明细（高速模式）
            items.Add(new RecipeItem { RecipeId = recipeA2Id, ItemName = "设定温度", ItemCode = "SET_TEMP", DataType = "Float", Offset = 200, Value = "70.0", Unit = "℃", MinValue = "50", MaxValue = "85", Sort = 1 });
            items.Add(new RecipeItem { RecipeId = recipeA2Id, ItemName = "设定压力", ItemCode = "SET_PRESS", DataType = "Float", Offset = 204, Value = "2.0", Unit = "MPa", MinValue = "1.0", MaxValue = "3.0", Sort = 2 });
            items.Add(new RecipeItem { RecipeId = recipeA2Id, ItemName = "运行速度", ItemCode = "SET_SPEED", DataType = "Int16", Offset = 208, Value = "1800", Unit = "rpm", MinValue = "1000", MaxValue = "2500", Sort = 3 });
            items.Add(new RecipeItem { RecipeId = recipeA2Id, ItemName = "加热功率", ItemCode = "HEAT_PWR", DataType = "Int32", Offset = 210, Value = "2500", Unit = "W", MinValue = "1000", MaxValue = "4000", Sort = 4 });
            items.Add(new RecipeItem { RecipeId = recipeA2Id, ItemName = "冷却强度", ItemCode = "COOL_INT", DataType = "Int16", Offset = 214, Value = "80", Unit = "%", MinValue = "20", MaxValue = "100", Sort = 5 });

            db.Insertable(items).ExecuteCommand();
            _logger.Info("[DB] 种子数据：模拟配方数据已插入。");
        }
    }
}
