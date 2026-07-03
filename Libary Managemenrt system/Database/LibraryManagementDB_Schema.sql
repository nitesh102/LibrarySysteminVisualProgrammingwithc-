-- ========================================================================
-- Library Management System - Complete Database Schema
-- SQL Server 2022 Compatible
-- Normalized to 3NF with Full Referential Integrity
-- ========================================================================

-- Create Database (uncomment if needed)
-- CREATE DATABASE LibraryManagementDB;
-- GO
-- USE LibraryManagementDB;
-- GO

-- ========================================================================
-- 1. USERS
-- ========================================================================
CREATE TABLE [dbo].[Users]
(
    [UserId]       INT              IDENTITY(1,1) NOT NULL,
    [Username]     NVARCHAR(50)     NOT NULL,
    [PasswordHash] NVARCHAR(256)    NOT NULL,
    [FullName]     NVARCHAR(100)    NOT NULL,
    [Email]        NVARCHAR(100)    NULL,
    [Phone]        NVARCHAR(20)     NULL,
    [Role]         NVARCHAR(20)     NOT NULL DEFAULT N'Librarian',
    [IsActive]     BIT              NOT NULL DEFAULT 1,
    [CreatedDate]  DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
    [UpdatedDate]  DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),

    CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED ([UserId]),
    CONSTRAINT [UQ_Users_Username] UNIQUE ([Username]),
    CONSTRAINT [CK_Users_Role] CHECK ([Role] IN (N'Admin', N'Librarian', N'Staff'))
);
GO

CREATE INDEX [IX_Users_IsActive] ON [dbo].[Users] ([IsActive]) INCLUDE ([FullName], [Role]);
GO

-- Prevent new user inserts (only admin allowed)
CREATE TRIGGER [dbo].[TR_Users_PreventInsert]
ON [dbo].[Users]
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted WHERE [Username] = N'admin')
    BEGIN
        INSERT INTO [dbo].[Users] ([Username], [PasswordHash], [FullName], [Email], [Phone], [Role], [IsActive])
        SELECT [Username], [PasswordHash], [FullName], [Email], [Phone], [Role], [IsActive]
        FROM inserted WHERE [Username] = N'admin';
    END
    ELSE
    BEGIN
        RAISERROR('New users cannot be added. Only admin is allowed.', 16, 1);
        ROLLBACK;
    END
END
GO

-- ========================================================================
-- 2. FACULTIES
-- ========================================================================
CREATE TABLE [dbo].[Faculties]
(
    [FacultyId]    INT              IDENTITY(1,1) NOT NULL,
    [FacultyCode]  NVARCHAR(20)     NOT NULL,
    [FacultyName]  NVARCHAR(100)    NOT NULL,
    [Description]  NVARCHAR(500)    NULL,
    [CreatedDate]  DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
    [UpdatedDate]  DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),

    CONSTRAINT [PK_Faculties] PRIMARY KEY CLUSTERED ([FacultyId]),
    CONSTRAINT [UQ_Faculties_FacultyCode] UNIQUE ([FacultyCode])
);
GO

-- ========================================================================
-- 3. BATCHES
-- ========================================================================
CREATE TABLE [dbo].[Batches]
(
    [BatchId]      INT              IDENTITY(1,1) NOT NULL,
    [BatchCode]    NVARCHAR(20)     NOT NULL,
    [BatchName]    NVARCHAR(100)    NOT NULL,
    [FacultyId]    INT              NOT NULL,
    [StartYear]    INT              NULL,
    [EndYear]      INT              NULL,
    [CreatedDate]  DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
    [UpdatedDate]  DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),

    CONSTRAINT [PK_Batches] PRIMARY KEY CLUSTERED ([BatchId]),
    CONSTRAINT [UQ_Batches_BatchCode] UNIQUE ([BatchCode]),
    CONSTRAINT [FK_Batches_FacultyId] FOREIGN KEY ([FacultyId])
        REFERENCES [dbo].[Faculties] ([FacultyId])
);
GO

CREATE INDEX [IX_Batches_FacultyId] ON [dbo].[Batches] ([FacultyId]);
GO

-- ========================================================================
-- 4. STUDENTS
-- ========================================================================
CREATE TABLE [dbo].[Students]
(
    [StudentId]    INT              IDENTITY(1,1) NOT NULL,
    [StudentCode]  NVARCHAR(20)     NOT NULL,
    [RollNumber]   NVARCHAR(20)     NOT NULL,
    [FirstName]    NVARCHAR(50)     NOT NULL,
    [LastName]     NVARCHAR(50)     NOT NULL,
    [Email]        NVARCHAR(100)    NULL,
    [Phone]        NVARCHAR(20)     NULL,
    [FacultyId]    INT              NOT NULL,
    [BatchId]      INT              NOT NULL,
    [IsActive]     BIT              NOT NULL DEFAULT 1,
    [CreatedDate]  DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
    [UpdatedDate]  DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),

    CONSTRAINT [PK_Students] PRIMARY KEY CLUSTERED ([StudentId]),
    CONSTRAINT [UQ_Students_StudentCode] UNIQUE ([StudentCode]),
    CONSTRAINT [FK_Students_FacultyId] FOREIGN KEY ([FacultyId])
        REFERENCES [dbo].[Faculties] ([FacultyId]),
    CONSTRAINT [FK_Students_BatchId] FOREIGN KEY ([BatchId])
        REFERENCES [dbo].[Batches] ([BatchId])
);
GO

CREATE INDEX [IX_Students_FacultyId] ON [dbo].[Students] ([FacultyId]);
CREATE INDEX [IX_Students_BatchId] ON [dbo].[Students] ([BatchId]);
CREATE INDEX [IX_Students_RollNumber] ON [dbo].[Students] ([RollNumber]);
CREATE INDEX [IX_Students_IsActive] ON [dbo].[Students] ([IsActive]) INCLUDE ([FirstName], [LastName], [StudentCode]);
GO

-- ========================================================================
-- 5. CATEGORIES
-- ========================================================================
CREATE TABLE [dbo].[Categories]
(
    [CategoryId]   INT              IDENTITY(1,1) NOT NULL,
    [CategoryCode] NVARCHAR(20)     NOT NULL,
    [CategoryName] NVARCHAR(100)    NOT NULL,
    [Description]  NVARCHAR(500)    NULL,
    [CreatedDate]  DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
    [UpdatedDate]  DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),

    CONSTRAINT [PK_Categories] PRIMARY KEY CLUSTERED ([CategoryId]),
    CONSTRAINT [UQ_Categories_CategoryCode] UNIQUE ([CategoryCode])
);
GO

-- ========================================================================
-- 6. AUTHORS
-- ========================================================================
CREATE TABLE [dbo].[Authors]
(
    [AuthorId]     INT              IDENTITY(1,1) NOT NULL,
    [AuthorCode]   NVARCHAR(20)     NOT NULL,
    [FirstName]    NVARCHAR(50)     NOT NULL,
    [LastName]     NVARCHAR(50)     NOT NULL,
    [Biography]    NVARCHAR(MAX)    NULL,
    [CreatedDate]  DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
    [UpdatedDate]  DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),

    CONSTRAINT [PK_Authors] PRIMARY KEY CLUSTERED ([AuthorId]),
    CONSTRAINT [UQ_Authors_AuthorCode] UNIQUE ([AuthorCode])
);
GO

CREATE INDEX [IX_Authors_FullName] ON [dbo].[Authors] ([LastName], [FirstName]);
GO

-- ========================================================================
-- 7. PUBLISHERS
-- ========================================================================
CREATE TABLE [dbo].[Publishers]
(
    [PublisherId]   INT              IDENTITY(1,1) NOT NULL,
    [PublisherCode] NVARCHAR(20)     NOT NULL,
    [PublisherName] NVARCHAR(100)    NOT NULL,
    [Address]       NVARCHAR(500)    NULL,
    [Phone]         NVARCHAR(20)     NULL,
    [Email]         NVARCHAR(100)    NULL,
    [CreatedDate]   DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
    [UpdatedDate]   DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),

    CONSTRAINT [PK_Publishers] PRIMARY KEY CLUSTERED ([PublisherId]),
    CONSTRAINT [UQ_Publishers_PublisherCode] UNIQUE ([PublisherCode])
);
GO

-- ========================================================================
-- 8. BOOKS
-- ========================================================================
CREATE TABLE [dbo].[Books]
(
    [BookId]        INT              IDENTITY(1,1) NOT NULL,
    [BookCode]      NVARCHAR(20)     NOT NULL,
    [Title]         NVARCHAR(500)    NOT NULL,
    [ISBN]          NVARCHAR(20)     NULL,
    [Edition]       NVARCHAR(50)     NULL,
    [PublicationYear] INT            NULL,
    [CategoryId]    INT              NOT NULL,
    [AuthorId]      INT              NOT NULL,
    [PublisherId]   INT              NOT NULL,
    [PageCount]     INT              NULL,
    [Description]   NVARCHAR(MAX)    NULL,
    [CreatedDate]   DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
    [UpdatedDate]   DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),

    CONSTRAINT [PK_Books] PRIMARY KEY CLUSTERED ([BookId]),
    CONSTRAINT [UQ_Books_BookCode] UNIQUE ([BookCode]),
    CONSTRAINT [FK_Books_CategoryId] FOREIGN KEY ([CategoryId])
        REFERENCES [dbo].[Categories] ([CategoryId]),
    CONSTRAINT [FK_Books_AuthorId] FOREIGN KEY ([AuthorId])
        REFERENCES [dbo].[Authors] ([AuthorId]),
    CONSTRAINT [FK_Books_PublisherId] FOREIGN KEY ([PublisherId])
        REFERENCES [dbo].[Publishers] ([PublisherId])
);
GO

CREATE INDEX [IX_Books_CategoryId] ON [dbo].[Books] ([CategoryId]);
CREATE INDEX [IX_Books_AuthorId] ON [dbo].[Books] ([AuthorId]);
CREATE INDEX [IX_Books_PublisherId] ON [dbo].[Books] ([PublisherId]);
CREATE INDEX [IX_Books_ISBN] ON [dbo].[Books] ([ISBN]) WHERE [ISBN] IS NOT NULL;
CREATE INDEX [IX_Books_Title] ON [dbo].[Books] ([Title]);
GO

-- ========================================================================
-- 9. BOOK COPIES
-- ========================================================================
CREATE TABLE [dbo].[BookCopies]
(
    [CopyId]          INT              IDENTITY(1,1) NOT NULL,
    [BookId]          INT              NOT NULL,
    [AccessionNumber] NVARCHAR(50)     NOT NULL,
    [Barcode]         NVARCHAR(50)     NOT NULL,
    [ShelfLocation]   NVARCHAR(50)     NULL,
    [Status]          NVARCHAR(20)     NOT NULL DEFAULT N'Available',
    [PurchaseDate]    DATE             NULL,
    [Price]           DECIMAL(10, 2)   NULL,
    [CreatedDate]     DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
    [UpdatedDate]     DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),

    CONSTRAINT [PK_BookCopies] PRIMARY KEY CLUSTERED ([CopyId]),
    CONSTRAINT [UQ_BookCopies_AccessionNumber] UNIQUE ([AccessionNumber]),
    CONSTRAINT [UQ_BookCopies_Barcode] UNIQUE ([Barcode]),
    CONSTRAINT [FK_BookCopies_BookId] FOREIGN KEY ([BookId])
        REFERENCES [dbo].[Books] ([BookId]),
    CONSTRAINT [CK_BookCopies_Status] CHECK ([Status] IN (
        N'Available', N'Issued', N'Damaged', N'Lost', N'WeededOut'
    ))
);
GO

CREATE INDEX [IX_BookCopies_BookId] ON [dbo].[BookCopies] ([BookId]);
CREATE INDEX [IX_BookCopies_Status] ON [dbo].[BookCopies] ([Status]) INCLUDE ([BookId]);
GO

-- ========================================================================
-- 10. ISSUE TRANSACTIONS
-- ========================================================================
CREATE TABLE [dbo].[IssueTransactions]
(
    [IssueId]       INT              IDENTITY(1,1) NOT NULL,
    [IssueNumber]   NVARCHAR(50)     NOT NULL,
    [StudentId]     INT              NOT NULL,
    [CopyId]        INT              NOT NULL,
    [IssueDate]     DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
    [DueDate]       DATETIME2        NOT NULL,
    [IssuedByUserId] INT             NOT NULL,
    [Status]        NVARCHAR(20)     NOT NULL DEFAULT N'Issued',
    [Remarks]       NVARCHAR(500)    NULL,
    [CreatedDate]   DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
    [UpdatedDate]   DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),

    CONSTRAINT [PK_IssueTransactions] PRIMARY KEY CLUSTERED ([IssueId]),
    CONSTRAINT [UQ_IssueTransactions_IssueNumber] UNIQUE ([IssueNumber]),
    CONSTRAINT [FK_IssueTransactions_StudentId] FOREIGN KEY ([StudentId])
        REFERENCES [dbo].[Students] ([StudentId]),
    CONSTRAINT [FK_IssueTransactions_CopyId] FOREIGN KEY ([CopyId])
        REFERENCES [dbo].[BookCopies] ([CopyId]),
    CONSTRAINT [FK_IssueTransactions_IssuedByUserId] FOREIGN KEY ([IssuedByUserId])
        REFERENCES [dbo].[Users] ([UserId]),
    CONSTRAINT [CK_IssueTransactions_Status] CHECK ([Status] IN (
        N'Issued', N'Returned', N'Overdue'
    ))
);
GO

CREATE INDEX [IX_IssueTransactions_StudentId] ON [dbo].[IssueTransactions] ([StudentId]);
CREATE INDEX [IX_IssueTransactions_CopyId] ON [dbo].[IssueTransactions] ([CopyId]);
CREATE INDEX [IX_IssueTransactions_Status] ON [dbo].[IssueTransactions] ([Status]) INCLUDE ([IssueNumber], [StudentId], [DueDate]);
CREATE INDEX [IX_IssueTransactions_DueDate] ON [dbo].[IssueTransactions] ([DueDate]) WHERE [Status] IN (N'Issued', N'Overdue');
GO

-- ========================================================================
-- 11. RETURN TRANSACTIONS
-- ========================================================================
CREATE TABLE [dbo].[ReturnTransactions]
(
    [ReturnId]        INT              IDENTITY(1,1) NOT NULL,
    [IssueId]         INT              NOT NULL,
    [ReturnDate]      DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
    [ReceivedByUserId] INT             NOT NULL,
    [FineAmount]      DECIMAL(10, 2)   NOT NULL DEFAULT 0,
    [FinePaid]        BIT              NOT NULL DEFAULT 0,
    [Remarks]         NVARCHAR(500)    NULL,
    [CreatedDate]     DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
    [UpdatedDate]     DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),

    CONSTRAINT [PK_ReturnTransactions] PRIMARY KEY CLUSTERED ([ReturnId]),
    CONSTRAINT [FK_ReturnTransactions_IssueId] FOREIGN KEY ([IssueId])
        REFERENCES [dbo].[IssueTransactions] ([IssueId]),
    CONSTRAINT [FK_ReturnTransactions_ReceivedByUserId] FOREIGN KEY ([ReceivedByUserId])
        REFERENCES [dbo].[Users] ([UserId])
);
GO

CREATE INDEX [IX_ReturnTransactions_IssueId] ON [dbo].[ReturnTransactions] ([IssueId]);
CREATE INDEX [IX_ReturnTransactions_ReturnDate] ON [dbo].[ReturnTransactions] ([ReturnDate]);
GO

-- ========================================================================
-- 12. FINE PAYMENTS
-- ========================================================================
CREATE TABLE [dbo].[FinePayments]
(
    [FineId]          INT              IDENTITY(1,1) NOT NULL,
    [ReturnId]        INT              NOT NULL,
    [Amount]          DECIMAL(10, 2)   NOT NULL,
    [PaymentDate]     DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
    [PaymentMode]     NVARCHAR(20)     NOT NULL DEFAULT N'Cash',
    [ReceivedByUserId] INT             NOT NULL,
    [Remarks]         NVARCHAR(500)    NULL,
    [CreatedDate]     DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
    [UpdatedDate]     DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),

    CONSTRAINT [PK_FinePayments] PRIMARY KEY CLUSTERED ([FineId]),
    CONSTRAINT [FK_FinePayments_ReturnId] FOREIGN KEY ([ReturnId])
        REFERENCES [dbo].[ReturnTransactions] ([ReturnId]),
    CONSTRAINT [FK_FinePayments_ReceivedByUserId] FOREIGN KEY ([ReceivedByUserId])
        REFERENCES [dbo].[Users] ([UserId]),
    CONSTRAINT [CK_FinePayments_PaymentMode] CHECK ([PaymentMode] IN (N'Cash', N'Card', N'Online', N'UPI'))
);
GO

CREATE INDEX [IX_FinePayments_ReturnId] ON [dbo].[FinePayments] ([ReturnId]);
CREATE INDEX [IX_FinePayments_PaymentDate] ON [dbo].[FinePayments] ([PaymentDate]);
GO

-- ========================================================================
-- 13. RESERVATIONS
-- ========================================================================
CREATE TABLE [dbo].[Reservations]
(
    [ReservationId]   INT              IDENTITY(1,1) NOT NULL,
    [StudentId]       INT              NOT NULL,
    [BookId]          INT              NOT NULL,
    [ReservationDate] DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
    [Status]          NVARCHAR(20)     NOT NULL DEFAULT N'Active',
    [ExpiryDate]      DATETIME2        NULL,
    [Notes]           NVARCHAR(500)    NULL,
    [CreatedDate]     DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
    [UpdatedDate]     DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),

    CONSTRAINT [PK_Reservations] PRIMARY KEY CLUSTERED ([ReservationId]),
    CONSTRAINT [FK_Reservations_StudentId] FOREIGN KEY ([StudentId])
        REFERENCES [dbo].[Students] ([StudentId]),
    CONSTRAINT [FK_Reservations_BookId] FOREIGN KEY ([BookId])
        REFERENCES [dbo].[Books] ([BookId]),
    CONSTRAINT [CK_Reservations_Status] CHECK ([Status] IN (
        N'Active', N'Fulfilled', N'Cancelled', N'Expired'
    ))
);
GO

CREATE INDEX [IX_Reservations_StudentId] ON [dbo].[Reservations] ([StudentId]);
CREATE INDEX [IX_Reservations_BookId] ON [dbo].[Reservations] ([BookId]);
CREATE INDEX [IX_Reservations_Status] ON [dbo].[Reservations] ([Status]) INCLUDE ([StudentId], [BookId]);
GO

-- ========================================================================
-- 14. LIBRARY SETTINGS
-- ========================================================================
CREATE TABLE [dbo].[LibrarySettings]
(
    [SettingId]    INT              IDENTITY(1,1) NOT NULL,
    [SettingKey]   NVARCHAR(100)    NOT NULL,
    [SettingValue] NVARCHAR(500)    NOT NULL,
    [Description]  NVARCHAR(500)    NULL,
    [CreatedDate]  DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
    [UpdatedDate]  DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),

    CONSTRAINT [PK_LibrarySettings] PRIMARY KEY CLUSTERED ([SettingId]),
    CONSTRAINT [UQ_LibrarySettings_SettingKey] UNIQUE ([SettingKey])
);
GO

-- ========================================================================
-- 15. AUDIT LOGS
-- ========================================================================
CREATE TABLE [dbo].[AuditLogs]
(
    [LogId]       BIGINT            IDENTITY(1,1) NOT NULL,
    [UserId]      INT               NULL,
    [Action]      NVARCHAR(100)     NOT NULL,
    [EntityType]  NVARCHAR(50)      NULL,
    [EntityId]    INT               NULL,
    [OldValues]   NVARCHAR(MAX)     NULL,
    [NewValues]   NVARCHAR(MAX)     NULL,
    [IpAddress]   NVARCHAR(50)      NULL,
    [Timestamp]   DATETIME2         NOT NULL DEFAULT SYSUTCDATETIME(),
    [CreatedDate] DATETIME2         NOT NULL DEFAULT SYSUTCDATETIME(),
    [UpdatedDate] DATETIME2         NOT NULL DEFAULT SYSUTCDATETIME(),

    CONSTRAINT [PK_AuditLogs] PRIMARY KEY CLUSTERED ([LogId]),
    CONSTRAINT [FK_AuditLogs_UserId] FOREIGN KEY ([UserId])
        REFERENCES [dbo].[Users] ([UserId])
);
GO

CREATE INDEX [IX_AuditLogs_UserId] ON [dbo].[AuditLogs] ([UserId]);
CREATE INDEX [IX_AuditLogs_Timestamp] ON [dbo].[AuditLogs] ([Timestamp] DESC);
CREATE INDEX [IX_AuditLogs_EntityType_EntityId] ON [dbo].[AuditLogs] ([EntityType], [EntityId]);
GO

-- ========================================================================
-- TRIGGER: Auto-update UpdatedDate on row modification
-- Applied to all tables
-- ========================================================================
GO
CREATE TRIGGER [dbo].[TR_Users_UpdatedDate]
ON [dbo].[Users] AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[Users] SET [UpdatedDate] = SYSUTCDATETIME()
    FROM [dbo].[Users] U INNER JOIN inserted I ON U.UserId = I.UserId;
END
GO

CREATE TRIGGER [dbo].[TR_Faculties_UpdatedDate]
ON [dbo].[Faculties] AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[Faculties] SET [UpdatedDate] = SYSUTCDATETIME()
    FROM [dbo].[Faculties] F INNER JOIN inserted I ON F.FacultyId = I.FacultyId;
END
GO

CREATE TRIGGER [dbo].[TR_Batches_UpdatedDate]
ON [dbo].[Batches] AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[Batches] SET [UpdatedDate] = SYSUTCDATETIME()
    FROM [dbo].[Batches] B INNER JOIN inserted I ON B.BatchId = I.BatchId;
END
GO

CREATE TRIGGER [dbo].[TR_Students_UpdatedDate]
ON [dbo].[Students] AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[Students] SET [UpdatedDate] = SYSUTCDATETIME()
    FROM [dbo].[Students] S INNER JOIN inserted I ON S.StudentId = I.StudentId;
END
GO

CREATE TRIGGER [dbo].[TR_Categories_UpdatedDate]
ON [dbo].[Categories] AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[Categories] SET [UpdatedDate] = SYSUTCDATETIME()
    FROM [dbo].[Categories] C INNER JOIN inserted I ON C.CategoryId = I.CategoryId;
END
GO

CREATE TRIGGER [dbo].[TR_Authors_UpdatedDate]
ON [dbo].[Authors] AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[Authors] SET [UpdatedDate] = SYSUTCDATETIME()
    FROM [dbo].[Authors] A INNER JOIN inserted I ON A.AuthorId = I.AuthorId;
END
GO

CREATE TRIGGER [dbo].[TR_Publishers_UpdatedDate]
ON [dbo].[Publishers] AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[Publishers] SET [UpdatedDate] = SYSUTCDATETIME()
    FROM [dbo].[Publishers] P INNER JOIN inserted I ON P.PublisherId = I.PublisherId;
END
GO

CREATE TRIGGER [dbo].[TR_Books_UpdatedDate]
ON [dbo].[Books] AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[Books] SET [UpdatedDate] = SYSUTCDATETIME()
    FROM [dbo].[Books] B INNER JOIN inserted I ON B.BookId = I.BookId;
END
GO

CREATE TRIGGER [dbo].[TR_BookCopies_UpdatedDate]
ON [dbo].[BookCopies] AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[BookCopies] SET [UpdatedDate] = SYSUTCDATETIME()
    FROM [dbo].[BookCopies] C INNER JOIN inserted I ON C.CopyId = I.CopyId;
END
GO

CREATE TRIGGER [dbo].[TR_IssueTransactions_UpdatedDate]
ON [dbo].[IssueTransactions] AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[IssueTransactions] SET [UpdatedDate] = SYSUTCDATETIME()
    FROM [dbo].[IssueTransactions] IT INNER JOIN inserted I ON IT.IssueId = I.IssueId;
END
GO

CREATE TRIGGER [dbo].[TR_ReturnTransactions_UpdatedDate]
ON [dbo].[ReturnTransactions] AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[ReturnTransactions] SET [UpdatedDate] = SYSUTCDATETIME()
    FROM [dbo].[ReturnTransactions] RT INNER JOIN inserted I ON RT.ReturnId = I.ReturnId;
END
GO

CREATE TRIGGER [dbo].[TR_FinePayments_UpdatedDate]
ON [dbo].[FinePayments] AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[FinePayments] SET [UpdatedDate] = SYSUTCDATETIME()
    FROM [dbo].[FinePayments] FP INNER JOIN inserted I ON FP.FineId = I.FineId;
END
GO

CREATE TRIGGER [dbo].[TR_Reservations_UpdatedDate]
ON [dbo].[Reservations] AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[Reservations] SET [UpdatedDate] = SYSUTCDATETIME()
    FROM [dbo].[Reservations] R INNER JOIN inserted I ON R.ReservationId = I.ReservationId;
END
GO

CREATE TRIGGER [dbo].[TR_LibrarySettings_UpdatedDate]
ON [dbo].[LibrarySettings] AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[LibrarySettings] SET [UpdatedDate] = SYSUTCDATETIME()
    FROM [dbo].[LibrarySettings] LS INNER JOIN inserted I ON LS.SettingId = I.SettingId;
END
GO

PRINT 'Library Management Database schema created successfully.';
GO
