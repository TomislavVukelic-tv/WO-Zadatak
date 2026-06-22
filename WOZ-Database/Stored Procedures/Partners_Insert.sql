CREATE PROCEDURE [dbo].[Partners_Insert]
    @FirstName NVARCHAR(255),
    @LastName NVARCHAR(255),
    @Address NVARCHAR(500) = NULL,
    @PartnerNumber CHAR(20),
    @CroatianPIN CHAR(11) = NULL,
    @PartnerTypeId INT,
    @CreatedByUser NVARCHAR(255),
    @IsForeign BIT,
    @ExternalCode VARCHAR(20),
    @Gender CHAR(1)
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
    VALUES
    (
        @FirstName,
        @LastName,
        @Address,
        @PartnerNumber,
        @CroatianPIN,
        @PartnerTypeId,
        @CreatedByUser,
        @IsForeign,
        @ExternalCode,
        @Gender
    );

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS PartnerId;
END;
