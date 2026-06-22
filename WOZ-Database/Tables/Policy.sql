CREATE TABLE [dbo].[Policy] (
	[Id] INT IDENTITY(1,1) NOT NULL,
    [PartnerId] INT NOT NULL,
    [PolicyNumber] VARCHAR(15) NOT NULL,
    [Amount] DECIMAL(18, 2) NOT NULL,
    [CreatedAtUtc] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),

    CONSTRAINT PK_Policy PRIMARY KEY ([Id]),

    CONSTRAINT FK_Policy_Partner FOREIGN KEY ([PartnerId]) 
        REFERENCES Partner([PartnerId]) ON DELETE CASCADE,

    CONSTRAINT CHK_Policy_PolicyNumber CHECK (LEN(TRIM([PolicyNumber])) >= 10)
);
GO;

CREATE NONCLUSTERED INDEX [IX_Policy_PartnerId] ON [dbo].[Policy] ([PartnerId]);
GO;