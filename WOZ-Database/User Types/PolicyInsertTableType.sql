CREATE TYPE [dbo].[PolicyInsertTableType] AS TABLE (
    [PartnerId] INT NOT NULL,
    [PolicyNumber] VARCHAR(15) NOT NULL,
    [Amount] DECIMAL(18, 2) NOT NULL
);