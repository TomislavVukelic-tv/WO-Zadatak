CREATE TYPE [dbo].[PartnerInsertTableType] AS TABLE (
    [FirstName] NVARCHAR(255) NOT NULL,
    [LastName] NVARCHAR(255) NOT NULL,
    [Address] NVARCHAR(500) NULL,
    [PartnerNumber] CHAR(20) NOT NULL,
    [CroatianPIN] CHAR(11) NULL,
    [PartnerTypeId] INT NOT NULL,
    [CreatedByUser] NVARCHAR(255) NOT NULL,
    [IsForeign] BIT NOT NULL,
    [ExternalCode] VARCHAR(20) NOT NULL,
    [Gender] CHAR(1) NOT NULL
);