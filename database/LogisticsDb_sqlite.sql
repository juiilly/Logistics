CREATE TABLE IF NOT EXISTS Users
(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    FullName TEXT NOT NULL,
    Email TEXT NOT NULL UNIQUE,
    PasswordHash TEXT NOT NULL,
    PasswordSalt TEXT NOT NULL,
    Role TEXT NOT NULL DEFAULT 'Admin',
    IsActive INTEGER NOT NULL DEFAULT 1,
    CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);

DROP TABLE IF EXISTS TeamMemberAddresses;
DROP TABLE IF EXISTS TeamMemberContacts;
DROP TABLE IF EXISTS TeamMemberEmails;
DROP TABLE IF EXISTS TeamMembers;

CREATE TABLE TeamMembers
(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL,
    CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TEXT NULL
);

CREATE TABLE TeamMemberEmails
(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    TeamMemberId INTEGER NOT NULL,
    Email TEXT NOT NULL,
    FOREIGN KEY (TeamMemberId) REFERENCES TeamMembers(Id) ON DELETE CASCADE
);

CREATE TABLE TeamMemberContacts
(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    TeamMemberId INTEGER NOT NULL,
    ContactNumber TEXT NOT NULL,
    FOREIGN KEY (TeamMemberId) REFERENCES TeamMembers(Id) ON DELETE CASCADE
);

CREATE TABLE TeamMemberAddresses
(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    TeamMemberId INTEGER NOT NULL,
    AddressLine TEXT NOT NULL,
    FOREIGN KEY (TeamMemberId) REFERENCES TeamMembers(Id) ON DELETE CASCADE
);

INSERT OR IGNORE INTO Users (FullName, Email, PasswordHash, PasswordSalt, Role)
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

INSERT INTO TeamMemberEmails (TeamMemberId, Email)
SELECT Id, 'aarav.ops@example.com' FROM TeamMembers WHERE Name = 'Aarav Sharma'
UNION ALL
SELECT Id, 'maya.dispatch@example.com' FROM TeamMembers WHERE Name = 'Maya Iyer';

INSERT INTO TeamMemberContacts (TeamMemberId, ContactNumber)
SELECT Id, '+91 98765 43210' FROM TeamMembers WHERE Name = 'Aarav Sharma'
UNION ALL
SELECT Id, '+91 91234 56789' FROM TeamMembers WHERE Name = 'Maya Iyer';

INSERT INTO TeamMemberAddresses (TeamMemberId, AddressLine)
SELECT Id, 'Warehouse 4, Nhava Sheva, Mumbai' FROM TeamMembers WHERE Name = 'Aarav Sharma'
UNION ALL
SELECT Id, 'Dispatch Hub, Whitefield, Bengaluru' FROM TeamMembers WHERE Name = 'Maya Iyer';