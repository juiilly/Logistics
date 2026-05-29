IF DB_ID('LogisticsDb') IS NULL
BEGIN
    CREATE DATABASE LogisticsDb;
END
GO

USE LogisticsDb;
GO

IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(120) NOT NULL,
        Email NVARCHAR(255) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(256) NOT NULL,
        PasswordSalt NVARCHAR(256) NOT NULL,
        Role NVARCHAR(50) NOT NULL DEFAULT 'Admin',
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    );
END
GO

IF OBJECT_ID('dbo.TeamMemberAddresses', 'U') IS NOT NULL DROP TABLE dbo.TeamMemberAddresses;
IF OBJECT_ID('dbo.TeamMemberContacts', 'U') IS NOT NULL DROP TABLE dbo.TeamMemberContacts;
IF OBJECT_ID('dbo.TeamMemberEmails', 'U') IS NOT NULL DROP TABLE dbo.TeamMemberEmails;
IF OBJECT_ID('dbo.TeamMembers', 'U') IS NOT NULL DROP TABLE dbo.TeamMembers;
GO

CREATE TABLE dbo.TeamMembers
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(120) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NULL
);
GO

CREATE TABLE dbo.TeamMemberEmails
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TeamMemberId INT NOT NULL,
    Email NVARCHAR(255) NOT NULL,
    CONSTRAINT FK_TeamMemberEmails_TeamMembers
        FOREIGN KEY (TeamMemberId) REFERENCES dbo.TeamMembers(Id) ON DELETE CASCADE
);
GO

CREATE TABLE dbo.TeamMemberContacts
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TeamMemberId INT NOT NULL,
    ContactNumber NVARCHAR(40) NOT NULL,
    CONSTRAINT FK_TeamMemberContacts_TeamMembers
        FOREIGN KEY (TeamMemberId) REFERENCES dbo.TeamMembers(Id) ON DELETE CASCADE
);
GO

CREATE TABLE dbo.TeamMemberAddresses
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TeamMemberId INT NOT NULL,
    AddressLine NVARCHAR(500) NOT NULL,
    CONSTRAINT FK_TeamMemberAddresses_TeamMembers
        FOREIGN KEY (TeamMemberId) REFERENCES dbo.TeamMembers(Id) ON DELETE CASCADE
);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = 'admin@logistics.local')
BEGIN
    INSERT INTO dbo.Users (FullName, Email, PasswordHash, PasswordSalt, Role)
    VALUES
    (
        'Logistics Admin',
        'admin@logistics.local',
        'S7hdMyi3GalkkT1c2/y1NYKeeh2sInDVV1/zTqCWosw=',
        'bG9naXN0aWNzLWRlbW8tc2FsdCEh',
        'Admin'
    );
END
GO

INSERT INTO dbo.TeamMembers (Name)
VALUES ('Aarav Sharma'), ('Maya Iyer');

DECLARE @AaravId INT = (SELECT Id FROM dbo.TeamMembers WHERE Name = 'Aarav Sharma');
DECLARE @MayaId INT = (SELECT Id FROM dbo.TeamMembers WHERE Name = 'Maya Iyer');

INSERT INTO dbo.TeamMemberEmails (TeamMemberId, Email)
VALUES (@AaravId, 'aarav.ops@example.com'), (@MayaId, 'maya.dispatch@example.com');

INSERT INTO dbo.TeamMemberContacts (TeamMemberId, ContactNumber)
VALUES (@AaravId, '+91 98765 43210'), (@MayaId, '+91 91234 56789');

INSERT INTO dbo.TeamMemberAddresses (TeamMemberId, AddressLine)
VALUES
(@AaravId, 'Warehouse 4, Nhava Sheva, Mumbai'),
(@MayaId, 'Dispatch Hub, Whitefield, Bengaluru');
GO

