CREATE PROCEDURE [dbo].[Partners_GetFilteredAndPaged]
    @Page           INT,
    @Results        INT,
    @Name           NVARCHAR(200) = NULL,
    @PartnerNumber  NVARCHAR(20)  = NULL,
    @CroatianPIN    NVARCHAR(11)  = NULL,
    @PartnerTypeId  INT           = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Offset     INT;
    DECLARE @TotalCount INT;
    DECLARE @MaxPage    INT;

    IF @Page    IS NULL OR @Page    < 1 SET @Page    = 1;
    IF @Results IS NULL OR @Results < 1 SET @Results = 25;

    IF LTRIM(RTRIM(ISNULL(@Name, '')))          = '' SET @Name          = NULL;
    IF LTRIM(RTRIM(ISNULL(@PartnerNumber, ''))) = '' SET @PartnerNumber = NULL;
    IF LTRIM(RTRIM(ISNULL(@CroatianPIN, '')))   = '' SET @CroatianPIN   = NULL;

    SELECT @TotalCount = COUNT([PartnerId])
    FROM [dbo].[v_PartnerList]
    WHERE (@Name          IS NULL OR [FullName]      LIKE '%' + @Name + '%')
      AND (@PartnerNumber IS NULL OR [PartnerNumber] LIKE '%' + @PartnerNumber + '%')
      AND (@CroatianPIN   IS NULL OR [CroatianPIN]   LIKE '%' + @CroatianPIN + '%')
      AND (@PartnerTypeId IS NULL OR [PartnerTypeId] = @PartnerTypeId);

    SET @MaxPage = CEILING(@TotalCount / CAST(@Results AS DECIMAL(18, 4)));

    IF @MaxPage < @Page
    BEGIN
        IF @MaxPage > 0
            SET @Page = @MaxPage;
        ELSE
            SET @Page = 1;
    END;

    SET @Offset = (@Page - 1) * @Results;

    SELECT
        @TotalCount AS TotalCount,
        @Page       AS Page,
        @Results    AS Results;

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
    WHERE (@Name          IS NULL OR [FullName]      LIKE '%' + @Name + '%')
      AND (@PartnerNumber IS NULL OR [PartnerNumber] LIKE '%' + @PartnerNumber + '%')
      AND (@CroatianPIN   IS NULL OR [CroatianPIN]   LIKE '%' + @CroatianPIN + '%')
      AND (@PartnerTypeId IS NULL OR [PartnerTypeId] = @PartnerTypeId)
    ORDER BY [CreatedAtUtc] DESC
    OFFSET @Offset ROWS
    FETCH NEXT @Results ROWS ONLY;
END;
