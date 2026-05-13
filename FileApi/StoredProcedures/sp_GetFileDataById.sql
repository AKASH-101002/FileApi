CREATE OR ALTER PROCEDURE sp_GetFileDataById
    @FileId INT
AS
BEGIN
    SELECT FileData
    FROM [File]
    WHERE Id = @FileId;
END;
GO