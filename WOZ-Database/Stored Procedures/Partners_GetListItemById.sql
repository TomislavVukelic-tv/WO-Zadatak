CREATE PROCEDURE [dbo].[Partners_GetListItemById]
    @PartnerId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [PartnerId],
        [FullName],
        [PartnerNumber],
        [CroatianPIN],
        [PartnerTypeId],
        [CreatedAtUtc],
        [IsForeign],
        [Gender],
        [PolicyCount],
        [TotalPolicyAmount],
        [IsFlagged]
    FROM [dbo].[v_PartnerList]
    WHERE [PartnerId] = @PartnerId;
END;
