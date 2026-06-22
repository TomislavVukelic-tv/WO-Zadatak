CREATE TABLE [dbo].[Partner] (
    [PartnerId] INT IDENTITY(1,1) NOT NULL,
    [FirstName] NVARCHAR(255) NOT NULL,
    [LastName] NVARCHAR(255) NOT NULL,
    [Address] NVARCHAR(500) NULL,
    [PartnerNumber] CHAR(20) NOT NULL,
    [CroatianPIN] CHAR(11) NULL,
    [PartnerTypeId] INT NOT NULL,
    [CreatedAtUtc] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedByUser] NVARCHAR(255) NOT NULL,
    [IsForeign] BIT NOT NULL,
    [ExternalCode] VARCHAR(20) NOT NULL,
    [Gender] CHAR(1) NOT NULL,

    [PolicyCount] INT NOT NULL DEFAULT 0,
    [TotalPolicyAmount] DECIMAL(18, 2) NOT NULL DEFAULT 0,

    CONSTRAINT PK_Partner PRIMARY KEY ([PartnerId]),

    CONSTRAINT UQ_Partner_ExternalCode UNIQUE ([ExternalCode]),
    CONSTRAINT UQ_Partner_PartnerNumber UNIQUE ([PartnerNumber]),

    CONSTRAINT CHK_Partner_FirstName CHECK (LEN(TRIM([FirstName])) >= 2),
    CONSTRAINT CHK_Partner_LastName CHECK (LEN(TRIM([LastName])) >= 2),
    CONSTRAINT CHK_Partner_PartnerNumber CHECK (LEN([PartnerNumber]) = 20 AND [PartnerNumber] NOT LIKE '%[^0-9]%'),
    CONSTRAINT CHK_Partner_CroatianPIN CHECK ([CroatianPIN] IS NULL OR (LEN([CroatianPIN]) = 11 AND [CroatianPIN] NOT LIKE '%[^0-9]%')),
    CONSTRAINT CHK_Partner_PartnerTypeId CHECK ([PartnerTypeId] IN (1, 2)),
    CONSTRAINT CHK_Partner_ExternalCode CHECK (LEN(TRIM([ExternalCode])) >= 10),
    CONSTRAINT CHK_Partner_Gender CHECK ([Gender] IN ('M', 'F', 'N'))
);
GO;

CREATE NONCLUSTERED INDEX [IX_Partner_CreatedAtUtc] ON [dbo].[Partner] ([CreatedAtUtc] DESC);
GO;