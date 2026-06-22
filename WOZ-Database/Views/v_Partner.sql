CREATE VIEW [dbo].[v_Partner] AS 
SELECT
    p.[PartnerId],
    p.[FirstName],
    p.[LastName],
    p.[FirstName] + ' ' + p.[LastName] AS FullName,
    p.[Address],
    p.[PartnerNumber],
    p.[CroatianPIN],
    p.[PartnerTypeId],
    p.[CreatedAtUtc],
    p.[CreatedByUser],
    p.[IsForeign],
    p.[ExternalCode],
    p.[Gender],
    p.[PolicyCount],
    p.[TotalPolicyAmount],
    CAST(CASE WHEN p.[PolicyCount] > 5 OR p.[TotalPolicyAmount] > 5000 THEN 1 ELSE 0 END AS BIT) AS IsFlagged
FROM 
    [dbo].[Partner] p;
