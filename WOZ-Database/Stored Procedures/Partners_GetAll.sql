CREATE PROCEDURE [dbo].[Partners_GetAll]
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
    ORDER BY [CreatedAtUtc] DESC;
END;
