CREATE PROCEDURE [dbo].[Policies_Insert]
    @PartnerId INT,
    @PolicyNumber VARCHAR(15),
    @Amount DECIMAL(18, 2)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO [dbo].[Policy]
    (
        [PartnerId],
        [PolicyNumber],
        [Amount]
    )
    VALUES
    (
        @PartnerId,
        @PolicyNumber,
        @Amount
    );

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;
END;
