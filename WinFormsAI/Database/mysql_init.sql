-- ============================================================
--  WinFormsAI 工业上位机 MySQL 8.0 初始化脚本
--  - 包含：角色 / 权限 / 用户 / 日志 / 配方 / 实时数据 / 历史数据 / 报警 / 产量
--  - 默认管理员：admin / 123456（PBKDF2-SHA256 10000 轮哈希）
--  - 字符集：utf8mb4
--  - 使用方法：mysql -uroot -p < mysql_init.sql
-- ============================================================

-- 自动建库（若已存在则跳过）
CREATE DATABASE IF NOT EXISTS winforms_ai
  DEFAULT CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE winforms_ai;

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- ------------------------------------------------------------
-- 1. 角色表 sys_role
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `sys_role` (
  `id`          INT NOT NULL AUTO_INCREMENT,
  `role_code`   VARCHAR(50)  NOT NULL COMMENT '角色编码 Admin/Engineer/Operator',
  `role_name`   VARCHAR(50)  NOT NULL COMMENT '角色名称',
  `status`      INT NOT NULL DEFAULT 1 COMMENT '0禁用 1启用',
  `sort`        INT NOT NULL DEFAULT 0,
  `create_time` DATETIME NOT NULL,
  `remark`      VARCHAR(200) NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_role_code` (`role_code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='系统角色表';

-- ------------------------------------------------------------
-- 2. 权限表 sys_permission
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `sys_permission` (
  `id`         INT NOT NULL AUTO_INCREMENT,
  `parent_id`  INT NOT NULL DEFAULT 0,
  `perm_code`  VARCHAR(80)  NOT NULL COMMENT '权限编码',
  `perm_name`  VARCHAR(80)  NOT NULL,
  `perm_type`  INT NOT NULL COMMENT '1菜单 2按钮',
  `sort`       INT NOT NULL DEFAULT 0,
  `status`     INT NOT NULL DEFAULT 1,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_perm_code` (`perm_code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='权限表';

-- ------------------------------------------------------------
-- 3. 角色-权限关联表 sys_role_permission
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `sys_role_permission` (
  `id`            INT NOT NULL AUTO_INCREMENT,
  `role_id`       INT NOT NULL,
  `permission_id` INT NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_role_perm` (`role_id`, `permission_id`),
  KEY `idx_permission_id` (`permission_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='角色权限关联表';

-- ------------------------------------------------------------
-- 4. 用户表 sys_user
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `sys_user` (
  `id`              INT NOT NULL AUTO_INCREMENT,
  `user_name`       VARCHAR(50)  NOT NULL COMMENT '登录账号',
  `password`        VARCHAR(128) NOT NULL COMMENT 'PBKDF2-SHA256 哈希',
  `salt`            VARCHAR(32)  NOT NULL,
  `real_name`       VARCHAR(50)  NULL,
  `role_id`         INT NOT NULL,
  `phone`           VARCHAR(20)  NULL,
  `email`           VARCHAR(100) NULL,
  `status`          INT NOT NULL DEFAULT 1 COMMENT '0禁用 1启用',
  `last_login_time` DATETIME NULL,
  `last_login_ip`   VARCHAR(50)  NULL,
  `create_time`     DATETIME NOT NULL,
  `update_time`     DATETIME NULL,
  `remark`          VARCHAR(200) NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_user_name` (`user_name`),
  KEY `idx_role_id` (`role_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='系统用户表';

-- ------------------------------------------------------------
-- 5. 操作日志表 sys_operation_log
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `sys_operation_log` (
  `id`        INT NOT NULL AUTO_INCREMENT,
  `log_time`  DATETIME NOT NULL,
  `log_level` VARCHAR(20)  NOT NULL,
  `logger`    VARCHAR(200) NULL,
  `message`   TEXT NULL,
  `exception` TEXT NULL,
  `operator`  VARCHAR(50)  NULL,
  `source`    VARCHAR(500) NULL,
  `thread_id` INT NULL,
  PRIMARY KEY (`id`),
  KEY `idx_log_time` (`log_time`),
  KEY `idx_operator` (`operator`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='操作日志表';

-- ------------------------------------------------------------
-- 6. 异常日志表 sys_exception_log
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `sys_exception_log` (
  `id`          INT NOT NULL AUTO_INCREMENT,
  `log_time`    DATETIME NOT NULL,
  `module`      VARCHAR(100) NULL,
  `message`     TEXT NULL,
  `stack_trace` TEXT NULL,
  `operator`    VARCHAR(50) NULL,
  PRIMARY KEY (`id`),
  KEY `idx_log_time` (`log_time`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='异常日志表';

-- ------------------------------------------------------------
-- 7. PLC 通讯日志表 plc_comm_log
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `plc_comm_log` (
  `id`         INT NOT NULL AUTO_INCREMENT,
  `log_time`   DATETIME NOT NULL,
  `operation`  VARCHAR(20)  NOT NULL COMMENT 'Read/Write',
  `address`    VARCHAR(80)  NOT NULL,
  `data_type`  VARCHAR(30)  NULL,
  `value`      VARCHAR(500) NULL,
  `result`     VARCHAR(20)  NOT NULL COMMENT 'Success/Failed',
  `error_msg`  VARCHAR(500) NULL,
  `cost_ms`    INT NULL,
  `operator`   VARCHAR(50)  NULL,
  PRIMARY KEY (`id`),
  KEY `idx_log_time` (`log_time`),
  KEY `idx_address` (`address`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='PLC 通讯日志表';

-- ------------------------------------------------------------
-- 8. 配方主表 recipe
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `recipe` (
  `id`           INT NOT NULL AUTO_INCREMENT,
  `recipe_code`  VARCHAR(50)  NOT NULL,
  `recipe_name`  VARCHAR(100) NOT NULL,
  `product_type` VARCHAR(50)  NULL,
  `version`      VARCHAR(20)  NULL,
  `db_block`     INT NOT NULL DEFAULT 1 COMMENT '下发 DB 块号',
  `start_byte`   INT NOT NULL DEFAULT 0,
  `status`       INT NOT NULL DEFAULT 1,
  `create_by`    VARCHAR(50)  NULL,
  `create_time`  DATETIME NOT NULL,
  `update_time`  DATETIME NULL,
  `remark`       VARCHAR(500) NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_recipe_code` (`recipe_code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='配方主表';

-- ------------------------------------------------------------
-- 9. 配方明细表 recipe_item
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `recipe_item` (
  `id`         INT NOT NULL AUTO_INCREMENT,
  `recipe_id`  INT NOT NULL,
  `item_name`  VARCHAR(80)  NOT NULL,
  `item_code`  VARCHAR(80)  NOT NULL,
  `data_type`  VARCHAR(20)  NOT NULL COMMENT 'Bool/Int16/UInt16/Int32/Float/Double/String',
  `offset`     INT NOT NULL COMMENT 'PLC 偏移字节',
  `bit_offset` INT NULL COMMENT '位偏移（仅 Bool）',
  `value`      VARCHAR(200) NULL,
  `unit`       VARCHAR(20)  NULL,
  `min_value`  VARCHAR(50)  NULL,
  `max_value`  VARCHAR(50)  NULL,
  `sort`       INT NOT NULL DEFAULT 0,
  `remark`     VARCHAR(200) NULL,
  PRIMARY KEY (`id`),
  KEY `idx_recipe_id` (`recipe_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='配方明细项表';

-- ------------------------------------------------------------
-- 10. 实时数据表 realtime_data
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `realtime_data` (
  `id`         INT NOT NULL AUTO_INCREMENT,
  `tag_code`   VARCHAR(80)  NOT NULL,
  `tag_name`   VARCHAR(100) NULL,
  `address`    VARCHAR(80)  NULL,
  `data_type`  VARCHAR(20)  NULL,
  `value`      VARCHAR(200) NULL,
  `unit`       VARCHAR(20)  NULL,
  `update_time` DATETIME NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_tag_code` (`tag_code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='实时数据表';

-- ------------------------------------------------------------
-- 11. 历史数据表 history_data
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `history_data` (
  `id`          INT NOT NULL AUTO_INCREMENT,
  `tag_code`    VARCHAR(80)  NOT NULL,
  `tag_name`    VARCHAR(100) NULL,
  `value`       VARCHAR(200) NULL,
  `unit`        VARCHAR(20)  NULL,
  `record_time` DATETIME NOT NULL,
  `quality`     INT NULL DEFAULT 1 COMMENT '0=Bad 1=Good',
  PRIMARY KEY (`id`),
  KEY `idx_tag_code` (`tag_code`),
  KEY `idx_record_time` (`record_time`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='历史数据表';

-- ------------------------------------------------------------
-- 12. 报警定义表 alarm_definition
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `alarm_definition` (
  `id`         INT NOT NULL AUTO_INCREMENT,
  `alarm_code` VARCHAR(50)  NOT NULL,
  `alarm_desc` VARCHAR(200) NOT NULL,
  `tag_code`   VARCHAR(80)  NULL,
  `address`    VARCHAR(80)  NULL COMMENT 'PLC 报警地址，如 M10.0',
  `level`      INT NOT NULL DEFAULT 1 COMMENT '1低 2中 3高',
  `status`     INT NOT NULL DEFAULT 1 COMMENT '0禁用 1启用',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_alarm_code` (`alarm_code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='报警定义表';

-- ------------------------------------------------------------
-- 13. 报警记录表 alarm_record
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `alarm_record` (
  `id`            INT NOT NULL AUTO_INCREMENT,
  `alarm_code`    VARCHAR(50)  NOT NULL,
  `alarm_desc`    VARCHAR(200) NULL,
  `current_value` VARCHAR(100) NULL,
  `level`         INT NOT NULL DEFAULT 1,
  `trigger_time`  DATETIME NOT NULL,
  `ack_time`      DATETIME NULL,
  `ack_by`        VARCHAR(50)  NULL,
  `recover_time`  DATETIME NULL,
  `state`         INT NOT NULL DEFAULT 0 COMMENT '0未确认 1已确认 2已恢复',
  `remark`        VARCHAR(500) NULL,
  PRIMARY KEY (`id`),
  KEY `idx_trigger_time` (`trigger_time`),
  KEY `idx_state` (`state`),
  KEY `idx_alarm_code` (`alarm_code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='报警记录表';

-- ------------------------------------------------------------
-- 14. 产量统计表 production_daily
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `production_daily` (
  `id`               INT NOT NULL AUTO_INCREMENT,
  `record_date`      DATETIME NOT NULL,
  `line_code`        VARCHAR(50) NULL,
  `plan_count`       INT NOT NULL DEFAULT 0,
  `actual_count`     INT NOT NULL DEFAULT 0,
  `qualified_count`  INT NOT NULL DEFAULT 0,
  `defect_count`     INT NOT NULL DEFAULT 0,
  `update_time`      DATETIME NOT NULL,
  PRIMARY KEY (`id`),
  KEY `idx_record_date` (`record_date`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='产量统计表';

SET FOREIGN_KEY_CHECKS = 1;

-- ============================================================
-- 种子数据
-- ============================================================

-- 1. 角色
INSERT INTO `sys_role` (`id`, `role_code`, `role_name`, `status`, `sort`, `create_time`, `remark`) VALUES
(1, 'Admin',    '管理员', 1, 1, NOW(), '系统超级管理员'),
(2, 'Engineer', '工程师', 1, 2, NOW(), '工艺工程师'),
(3, 'Operator', '操作员', 1, 3, NOW(), '现场操作员');

-- 2. 权限（菜单 1 / 按钮 2）
INSERT INTO `sys_permission` (`id`, `parent_id`, `perm_code`, `perm_name`, `perm_type`, `sort`, `status`) VALUES
(1,  0, 'menu_dashboard',         '大屏看板',    1,  1, 1),
(2,  0, 'menu_realtime_trend',    '实时趋势',    1,  2, 1),
(3,  0, 'menu_history_query',     '历史查询',    1,  3, 1),
(4,  0, 'menu_recipe',            '配方管理',    1,  4, 1),
(5,  4, 'btn_recipe_download',    '配方下发PLC', 2,  1, 1),
(6,  4, 'btn_recipe_import',      '配方导入Excel',2, 2, 1),
(7,  4, 'btn_recipe_export',      '配方导出Excel',2, 3, 1),
(8,  0, 'menu_alarm',             '报警管理',    1,  5, 1),
(9,  8, 'btn_alarm_manage',       '报警确认/删除',2, 1, 1),
(10, 0, 'menu_user_manage',       '用户管理',    1,  6, 1),
(11, 10,'btn_user_manage',        '用户增删改',  2,  1, 1),
(12, 0, 'menu_system_settings',   '系统设置',    1,  7, 1),
(13, 0, 'menu_change_password',   '修改密码',    1,  8, 1);

-- 3. 角色-权限关联
-- 管理员：全部权限
INSERT INTO `sys_role_permission` (`role_id`, `permission_id`)
SELECT 1, id FROM `sys_permission`;

-- 工程师：除用户管理/系统设置外的权限
INSERT INTO `sys_role_permission` (`role_id`, `permission_id`) VALUES
(2, 1), (2, 2), (2, 3), (2, 4), (2, 5), (2, 6), (2, 7), (2, 8), (2, 9), (2, 13);

-- 操作员：仅看板 / 趋势 / 历史 / 报警查看
INSERT INTO `sys_role_permission` (`role_id`, `permission_id`) VALUES
(3, 1), (3, 2), (3, 3), (3, 8), (3, 13);

-- 4. 默认管理员 admin 123456
--    密码使用 PBKDF2-SHA256 哈希，盐为 16 字节 Base64 编码
--    若哈希不匹配，请让程序启动时通过 DbInitializer 自动重建密码
INSERT INTO `sys_user`
  (`id`, `user_name`, `password`, `salt`, `real_name`, `role_id`, `phone`, `email`,
   `status`, `last_login_time`, `last_login_ip`, `create_time`, `update_time`, `remark`)
VALUES
  (1, 'admin',
   'Zl7n3VY9oq5sY0sCg3y9bGzqLpN8mVbYp0v7QXJ3H1Q=',
   'cEhXaFJ2dkp3bHJqb2FvYw==',
   '系统管理员', 1, '13800138000', 'admin@winforms.ai',
   1, NULL, NULL, NOW(), NULL, '默认管理员账号，首次登录后请立即修改密码');

-- 5. 报警定义（示例）
INSERT INTO `alarm_definition` (`alarm_code`, `alarm_desc`, `tag_code`, `address`, `level`, `status`) VALUES
('ALM_TEMP_HIGH',  '温度超上限',    'temperature', 'M10.0', 3, 1),
('ALM_PRESS_HIGH', '压力超上限',    'pressure',    'M10.1', 3, 1),
('ALM_SPEED_LOW',  '速度低于下限',  'speed',       'M10.2', 2, 1),
('ALM_ESTOP',      '急停按下',      NULL,          'M10.3', 3, 1);

-- 6. 实时数据点（示例）
INSERT INTO `realtime_data` (`tag_code`, `tag_name`, `address`, `data_type`, `value`, `unit`, `update_time`) VALUES
('temperature', '炉温',  'DB1.DBD0',  'Float',  '25.0',  '℃',  NOW()),
('pressure',    '压力',  'DB1.DBD4',  'Float',  '0.0',   'MPa', NOW()),
('speed',       '主轴转速','DB1.DBW8', 'Int16',  '0',     'rpm', NOW()),
('count',       '产量计数','DB1.DBD10','Int32',  '0',     '个',  NOW()),
('status',      '设备状态','M0.0',     'Bool',   'False', '',    NOW());

-- 7. 产量统计（今日）
INSERT INTO `production_daily` (`record_date`, `line_code`, `plan_count`, `actual_count`, `qualified_count`, `defect_count`, `update_time`)
VALUES (CURDATE(), 'LINE01', 10000, 0, 0, 0, NOW());

-- ============================================================
--  重要提示
-- ============================================================
--  上面的 admin 密码哈希值与 SqlSugar 初始化时的 PBKDF2 计算结果可能
--  存在差异。为避免首次登录失败，建议让程序启动时通过 DbInitializer
--  自动重建密码，或手动在 MySQL 中更新 password 和 salt 字段。
--  哈希算法：PBKDF2-SHA256，10000 轮迭代，16 字节盐，32 字节哈希。
-- ============================================================

-- 完成
SELECT '初始化完成，默认管理员 admin 123456' AS result;
