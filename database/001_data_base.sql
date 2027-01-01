CREATE DATABASE FileManagerDB;
GO

USE FileManagerDB;
GO

CREATE TABLE dbo.Files
(
    Id UNIQUEIDENTIFIER NOT NULL
        DEFAULT NEWSEQUENTIALID(),

    OriginalName NVARCHAR(255) NOT NULL,
    StorageKey NVARCHAR(500) NOT NULL,
    ContentType NVARCHAR(150) NULL,
    SizeBytes BIGINT NOT NULL,
    CreatedAt DATETIME2 NOT NULL
        DEFAULT SYSUTCDATETIME(),

    Status INT NOT NULL DEFAULT 0,

    CONSTRAINT PK_Files PRIMARY KEY (Id),
    CONSTRAINT UQ_Files_StorageKey UNIQUE (StorageKey),
    CONSTRAINT CK_Files_SizeBytes CHECK (SizeBytes >= 0)
);
GO

CREATE TABLE dbo.Jobs
(
    Id UNIQUEIDENTIFIER NOT NULL
        DEFAULT NEWSEQUENTIALID(),

    FileId UNIQUEIDENTIFIER NOT NULL,
    JobType NVARCHAR(100) NOT NULL,
    Status INT NOT NULL DEFAULT 0,

    CreatedAt DATETIME2 NOT NULL
        DEFAULT SYSUTCDATETIME(),

    CompletedAt DATETIME2 NULL,
    Attempts INT NOT NULL DEFAULT 0,
    ErrorMessage NVARCHAR(MAX) NULL,

    CONSTRAINT PK_Jobs PRIMARY KEY (Id),

    CONSTRAINT FK_Jobs_Files
        FOREIGN KEY (FileId)
        REFERENCES dbo.Files(Id),

    CONSTRAINT CK_Jobs_Attempts CHECK (Attempts >= 0)
);
GO

CREATE INDEX IX_Jobs_FileId ON dbo.Jobs(FileId);
CREATE INDEX IX_Jobs_Status_CreatedAt
    ON dbo.Jobs(Status, CreatedAt);
GO