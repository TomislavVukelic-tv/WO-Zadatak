CREATE PROCEDURE [dbo].[Partners_GetAllForDropdown]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [PartnerId],
        [FullName],
        [PartnerNumber],
        [PartnerTypeId]
    FROM [dbo].[v_PartnerList]
    ORDER BY [CreatedAtUtc] DESC;
END;
