-- 备份并停止所有应用实例，在当前 AppBox 数据库执行。仅清理同一用户多余的在线状态。
-- 按最后活动时间保留一条，未记录活动时间时按登录时间，时间相同时保留 ID 较大的一条。
SET XACT_ABORT ON;
BEGIN TRANSACTION;

;WITH Ranked AS (
    SELECT ROW_NUMBER() OVER (
        PARTITION BY UserID
        ORDER BY COALESCE(UpdateTime, LoginTime) DESC, ID DESC
    ) AS rn
    FROM dbo.Onlines WITH (TABLOCKX, HOLDLOCK)
)
DELETE FROM Ranked WHERE rn > 1;

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes AS i
    WHERE i.object_id = OBJECT_ID(N'dbo.Onlines')
      AND i.is_unique = 1 AND i.is_disabled = 0 AND i.has_filter = 0
      AND INDEX_COL(N'dbo.Onlines', i.index_id, 1) = N'UserID'
      AND INDEX_COL(N'dbo.Onlines', i.index_id, 2) IS NULL
)
    CREATE UNIQUE INDEX UX_Onlines_UserID ON dbo.Onlines (UserID);

COMMIT TRANSACTION;
