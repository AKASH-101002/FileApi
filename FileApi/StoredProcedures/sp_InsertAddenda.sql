CREATE OR ALTER PROCEDURE sp_InsertAddenda
    @FileId INT,
    @TransactionId INT,
    @Addenda VARCHAR(200)
AS
BEGIN
    INSERT INTO FileAddenda
    (
        FileId,
        TransactionId,
        Addenda
    )
    VALUES
    (
        @FileId,
        @TransactionId,
        @Addenda
    );
END;
GO