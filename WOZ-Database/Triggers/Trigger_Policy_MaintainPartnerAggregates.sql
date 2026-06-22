CREATE TRIGGER [dbo].[Trigger_Policy_MaintainPartnerAggregates]
    ON [dbo].[Policy]
    AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Affected TABLE ([PartnerId] INT PRIMARY KEY);

    INSERT INTO @Affected ([PartnerId])
    SELECT [PartnerId] FROM inserted
    UNION
    SELECT [PartnerId] FROM deleted;

    UPDATE p
    SET
        p.[PolicyCount]       = ISNULL(agg.[Cnt], 0),
        p.[TotalPolicyAmount] = ISNULL(agg.[Total], 0)
    FROM [dbo].[Partner] p
    INNER JOIN @Affected a ON a.[PartnerId] = p.[PartnerId]
    OUTER APPLY (
        SELECT
            COUNT(pol.[Id])   AS Cnt,
            SUM(pol.[Amount]) AS Total
        FROM [dbo].[Policy] pol
        WHERE pol.[PartnerId] = p.[PartnerId]
    ) agg;
END;
