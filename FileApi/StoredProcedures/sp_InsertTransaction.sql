CREATE OR ALTER PROCEDURE sp_InsertTransaction
    @Name VARCHAR(100),
    @RoutingNumber VARCHAR(20),
    @AccountNumber VARCHAR(30),
    @TransactionCode VARCHAR(50),
    @Amount DECIMAL(18,2),
    @ConvenienceFee DECIMAL(18,2),
    @EntrySubClassCode VARCHAR(20),
    @FileId INT,
    @CreatedBy VARCHAR(100),
    @AddendaIndicator INT,
    @TransactionId INT OUTPUT
AS
BEGIN
    INSERT INTO FileTransaction
    (
        Name,
        RoutingNumber,
        AccountNumber,
        TransactionCode,
        Amount,
        ConvenienceFee,
        EntrySubClassCode,
        FileId,
        CreatedBy,
        AddendaIndicator
    )
    VALUES
    (
        @Name,
        @RoutingNumber,
        @AccountNumber,
        @TransactionCode,
        @Amount,
        @ConvenienceFee,
        @EntrySubClassCode,
        @FileId,
        @CreatedBy,
        @AddendaIndicator
    );

    SET @TransactionId = SCOPE_IDENTITY();
END;
GO