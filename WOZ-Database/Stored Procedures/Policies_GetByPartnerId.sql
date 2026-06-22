CREATE PROCEDURE [dbo].[Policies_GetByPartnerId]
    @PartnerId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [Id],
        [PartnerId],
        [PolicyNumber],
        [Amount],
        [CreatedAtUtc]
    FROM 
        [dbo].[Policy]
    WHERE 
        [PartnerId] = @PartnerId;
END;
