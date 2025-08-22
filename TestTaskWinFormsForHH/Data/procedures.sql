USE HHWinFormsDB;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Status_List
AS
BEGIN
    SET NOCOUNT ON;

    SELECT id, name 
    FROM dbo.[status] 
    ORDER BY name;
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_Posts_List
AS
BEGIN
    SET NOCOUNT ON;

    SELECT id, name 
    FROM dbo.[posts] 
    ORDER BY name;
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_Deps_List
AS
BEGIN
    SET NOCOUNT ON;

    SELECT id, name 
    FROM dbo.[deps] 
    ORDER BY name;
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_Persons_List
    @StatusId      INT           = NULL,
    @DepId         INT           = NULL,
    @PostId        INT           = NULL,
    @LastNameLike  NVARCHAR(100) = NULL,
    @OrderBy       NVARCHAR(50)  = N'fio',
    @OrderDir      NVARCHAR(4)   = N'ASC'
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @sql NVARCHAR(MAX);

    SET @sql = 
N'SELECT 
      p.id,
      CONCAT(p.last_name, N'' '', LEFT(p.first_name,1), N''.'', N'' '', LEFT(p.second_name,1), N''.'') AS fio,
      s.name  AS status_name,
      d.name  AS dep_name,
      po.name AS post_name,
      p.date_employ,
      p.date_uneploy
  FROM dbo.[persons] p
  JOIN dbo.[status] s ON s.id = p.[status]
  JOIN dbo.[deps]   d ON d.id = p.[id_dep]
  JOIN dbo.[posts] po ON po.id = p.[id_post]
  WHERE (@StatusId IS NULL OR p.[status] = @StatusId)
    AND (@DepId    IS NULL OR p.[id_dep] = @DepId)
    AND (@PostId   IS NULL OR p.[id_post] = @PostId)
    AND (@LastNameLike IS NULL OR p.[last_name] LIKE N''%'' + @LastNameLike + N''%'')';

    DECLARE @OrderBySql NVARCHAR(200) =
        CASE LOWER(@OrderBy)
            WHEN N'fio'          THEN N' ORDER BY fio'
            WHEN N'status'       THEN N' ORDER BY status_name'
            WHEN N'dep'          THEN N' ORDER BY dep_name'
            WHEN N'post'         THEN N' ORDER BY post_name'
            WHEN N'date_employ'  THEN N' ORDER BY p.date_employ'
            WHEN N'date_uneploy' THEN N' ORDER BY p.date_uneploy'
            ELSE N' ORDER BY fio'
        END;

    DECLARE @OrderDirSql NVARCHAR(10) = CASE UPPER(@OrderDir) WHEN 'DESC' THEN ' DESC' ELSE ' ASC' END;

    SET @sql += @OrderBySql + @OrderDirSql;

    EXEC sp_executesql @sql,
        N'@StatusId INT, @DepId INT, @PostId INT, @LastNameLike NVARCHAR(100)',
        @StatusId=@StatusId, @DepId=@DepId, @PostId=@PostId, @LastNameLike=@LastNameLike;
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_Persons_StatsByDay
    @StatusId INT,
    @DateFrom DATE,
    @DateTo   DATE,
    @Mode     NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    IF @DateFrom IS NULL OR @DateTo IS NULL OR @DateFrom > @DateTo
    BEGIN
        RAISERROR(N'Неверный период', 16, 1);
        RETURN;
    END;

    ;WITH Dates AS (
        SELECT @DateFrom AS d
        UNION ALL
        SELECT DATEADD(DAY, 1, d)
        FROM Dates
        WHERE d < @DateTo
    )
    SELECT 
        d.d AS [day],
        COUNT(p.id) AS cnt
    FROM Dates d
    LEFT JOIN dbo.[persons] p
      ON (
            (@Mode = N'employ'  AND CAST(p.date_employ  AS DATE) = d.d)
         OR (@Mode = N'uneploy' AND CAST(p.date_uneploy AS DATE) = d.d)
         )
     AND p.[status] = @StatusId
    GROUP BY d.d
    ORDER BY d.d
    OPTION (MAXRECURSION 32767);
END
GO