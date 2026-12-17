IF COL_LENGTH('dbo.Fees_Altahsil', 'EntityType') IS NULL
BEGIN
    ALTER TABLE dbo.Fees_Altahsil
        ADD EntityType int NULL;
END
GO

IF COL_LENGTH('dbo.Fees_Altahsil', 'EntityId') IS NULL
BEGIN
    ALTER TABLE dbo.Fees_Altahsil
        ADD EntityId bigint NULL;
END
GO
