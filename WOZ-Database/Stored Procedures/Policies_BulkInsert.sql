CREATE PROCEDURE [dbo].[Policies_BulkInsert]
    @Policies dbo.PolicyInsertTableType READONLY
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO [dbo].[Policy]
    (
        [PartnerId],
        [PolicyNumber],
        [Amount]
    )
    SELECT
        [PartnerId],
        [PolicyNumber],
        [Amount]
    FROM @Policies;
END;
