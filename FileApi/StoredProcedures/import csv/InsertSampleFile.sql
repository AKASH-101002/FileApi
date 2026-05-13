INSERT INTO [File] (FileData)
SELECT BulkColumn
FROM OPENROWSET
(
    BULK 'C:\Files\transactions.csv',
    SINGLE_BLOB
) AS FileData;