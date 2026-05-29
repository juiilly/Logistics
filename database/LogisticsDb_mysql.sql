CREATE DATABASE IF NOT EXISTS LogisticsDb;
USE LogisticsDb;

CREATE TABLE IF NOT EXISTS Users
(
    Id INT AUTO_INCREMENT PRIMARY KEY,
    FullName VARCHAR(120) NOT NULL,
    Email VARCHAR(255) NOT NULL UNIQUE,
    PasswordHash VARCHAR(256) NOT NULL,
    PasswordSalt VARCHAR(256) NOT NULL,
    Role VARCHAR(50) NOT NULL DEFAULT 'Admin',
    IsActive TINYINT(1) NOT NULL DEFAULT 1,
    CreatedAt TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

DROP TABLE IF EXISTS TeamMemberAddresses;
DROP TABLE IF EXISTS TeamMemberContacts;
DROP TABLE IF EXISTS TeamMemberEmails;
DROP TABLE IF EXISTS TeamMembers;

CREATE TABLE TeamMembers
(
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(120) NOT NULL,
    CreatedAt TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP NULL
);

CREATE TABLE TeamMemberEmails
(
    Id INT AUTO_INCREMENT PRIMARY KEY,
    TeamMemberId INT NOT NULL,
    Email VARCHAR(255) NOT NULL,
    CONSTRAINT FK_TeamMemberEmails_TeamMembers
        FOREIGN KEY (TeamMemberId) REFERENCES TeamMembers(Id) ON DELETE CASCADE
);

CREATE TABLE TeamMemberContacts
(
    Id INT AUTO_INCREMENT PRIMARY KEY,
    TeamMemberId INT NOT NULL,
    ContactNumber VARCHAR(20) NOT NULL,
    CONSTRAINT FK_TeamMemberContacts_TeamMembers
        FOREIGN KEY (TeamMemberId) REFERENCES TeamMembers(Id) ON DELETE CASCADE
);

CREATE TABLE TeamMemberAddresses
(
    Id INT AUTO_INCREMENT PRIMARY KEY,
    TeamMemberId INT NOT NULL,
    AddressLine VARCHAR(500) NOT NULL,
    CONSTRAINT FK_TeamMemberAddresses_TeamMembers
        FOREIGN KEY (TeamMemberId) REFERENCES TeamMembers(Id) ON DELETE CASCADE
);

INSERT IGNORE INTO Users (FullName, Email, PasswordHash, PasswordSalt, Role)
VALUES
(
    'Logistics Admin',
    'admin@logistics.local',
    'S7hdMyi3GalkkT1c2/y1NYKeeh2sInDVV1/zTqCWosw=',
    'bG9naXN0aWNzLWRlbW8tc2FsdCEh',
    'Admin'
);

INSERT INTO TeamMembers (Name)
VALUES ('Aarav Sharma'), ('Maya Iyer');

SET @AaravId = (SELECT Id FROM TeamMembers WHERE Name = 'Aarav Sharma');
SET @MayaId = (SELECT Id FROM TeamMembers WHERE Name = 'Maya Iyer');

INSERT INTO TeamMemberEmails (TeamMemberId, Email)
VALUES (@AaravId, 'aarav.ops@example.com'), (@MayaId, 'maya.dispatch@example.com');

INSERT INTO TeamMemberContacts (TeamMemberId, ContactNumber)
VALUES (@AaravId, '+91 98765 43210'), (@MayaId, '+91 91234 56789');

INSERT INTO TeamMemberAddresses (TeamMemberId, AddressLine)
VALUES
(@AaravId, 'Warehouse 4, Nhava Sheva, Mumbai'),
(@MayaId, 'Dispatch Hub, Whitefield, Bengaluru');