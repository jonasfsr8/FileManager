
-- Alterações incrementais para o processamento de Jobs

SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF COL_LENGTH('dbo.Files', 'Sha256') IS NULL
    ALTER TABLE dbo.Files ADD Sha256 NVARCHAR(64) NULL;

IF COL_LENGTH('dbo.Jobs', 'LeaseId') IS NULL
    ALTER TABLE dbo.Jobs ADD LeaseId UNIQUEIDENTIFIER NULL;

IF COL_LENGTH('dbo.Jobs', 'LeaseUntil') IS NULL
    ALTER TABLE dbo.Jobs ADD LeaseUntil DATETIME2 NULL;

COMMIT TRANSACTION;