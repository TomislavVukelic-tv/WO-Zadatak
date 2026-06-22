CREATE PROCEDURE [dbo].[Partners_BulkInsert]
    @Partners dbo.PartnerInsertTableType READONLY
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO [dbo].[Partner]
    (
        [FirstName],
        [LastName],
        [Address],
        [PartnerNumber],
        [CroatianPIN],
        [PartnerTypeId],
        [CreatedByUser],
        [IsForeign],
        [ExternalCode],
        [Gender]
    )
    OUTPUT inserted.[PartnerNumber], inserted.[PartnerId]
    SELECT
        [FirstName],
        [LastName],
        [Address],
        [PartnerNumber],
        [CroatianPIN],
        [PartnerTypeId],
        [CreatedByUser],
        [IsForeign],
        [ExternalCode],
        [Gender]
    FROM @Partners;
END;
