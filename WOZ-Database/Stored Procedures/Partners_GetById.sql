CREATE PROCEDURE [dbo].[Partners_GetById]
    @PartnerId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [PartnerId],
        [FullName],
        [Address],
        [PartnerNumber],
        [CroatianPIN],
        [PartnerTypeId],
        [CreatedAtUtc],
        [CreatedByUser],
        [IsForeign],
        [ExternalCode],
        [Gender],
        [PolicyCount],
        [TotalPolicyAmount],
        [IsFlagged]
    FROM [dbo].[v_Partner]
    WHERE [PartnerId] = @PartnerId;
END;
