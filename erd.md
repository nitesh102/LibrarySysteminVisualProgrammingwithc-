# Entity Relationship Diagram — Library Management System

```
TABLE USERS {
    UserId INT PK
    Username NVARCHAR(50)
    PasswordHash NVARCHAR(256)
    FullName NVARCHAR(100)
    Email NVARCHAR(100)
    Phone NVARCHAR(20)
    Role NVARCHAR(20)
    IsActive BIT
}

TABLE FACULTIES {
    FacultyId INT PK
    FacultyCode NVARCHAR(20)
    FacultyName NVARCHAR(100)
    Description NVARCHAR(500)
}

TABLE BATCHES {
    BatchId INT PK
    BatchCode NVARCHAR(20)
    BatchName NVARCHAR(100)
    FacultyId INT FK
    StartYear INT
    EndYear INT
}

TABLE STUDENTS {
    StudentId INT PK
    StudentCode NVARCHAR(20)
    RollNumber NVARCHAR(20)
    FirstName NVARCHAR(50)
    LastName NVARCHAR(50)
    Email NVARCHAR(100)
    Phone NVARCHAR(20)
    FacultyId INT FK
    BatchId INT FK
    IsActive BIT
}

TABLE CATEGORIES {
    CategoryId INT PK
    CategoryCode NVARCHAR(20)
    CategoryName NVARCHAR(100)
    Description NVARCHAR(500)
}

TABLE AUTHORS {
    AuthorId INT PK
    AuthorCode NVARCHAR(20)
    FirstName NVARCHAR(50)
    LastName NVARCHAR(50)
    Biography NVARCHAR(MAX)
}

TABLE PUBLISHERS {
    PublisherId INT PK
    PublisherCode NVARCHAR(20)
    PublisherName NVARCHAR(100)
    Address NVARCHAR(500)
    Phone NVARCHAR(20)
    Email NVARCHAR(100)
}

TABLE BOOKS {
    BookId INT PK
    BookCode NVARCHAR(20)
    Title NVARCHAR(500)
    ISBN NVARCHAR(20)
    Edition NVARCHAR(50)
    PublicationYear INT
    CategoryId INT FK
    AuthorId INT FK
    PublisherId INT FK
    PageCount INT
}

TABLE BOOK_COPIES {
    CopyId INT PK
    BookId INT FK
    AccessionNumber NVARCHAR(50)
    Barcode NVARCHAR(50)
    ShelfLocation NVARCHAR(50)
    Status NVARCHAR(20)
    PurchaseDate DATE
    Price DECIMAL(10,2)
}

TABLE ISSUE_TRANSACTIONS {
    IssueId INT PK
    IssueNumber NVARCHAR(50)
    StudentId INT FK
    CopyId INT FK
    IssueDate DATETIME2
    DueDate DATETIME2
    IssuedByUserId INT FK
    Status NVARCHAR(20)
}

TABLE RETURN_TRANSACTIONS {
    ReturnId INT PK
    IssueId INT FK
    ReturnDate DATETIME2
    ReceivedByUserId INT FK
    FineAmount DECIMAL(10,2)
    FinePaid BIT
}

TABLE FINE_PAYMENTS {
    FineId INT PK
    ReturnId INT FK
    Amount DECIMAL(10,2)
    PaymentDate DATETIME2
    PaymentMode NVARCHAR(20)
    ReceivedByUserId INT FK
}

TABLE RESERVATIONS {
    ReservationId INT PK
    StudentId INT FK
    BookId INT FK
    ReservationDate DATETIME2
    Status NVARCHAR(20)
    ExpiryDate DATETIME2
    Notes NVARCHAR(500)
}

TABLE AUDIT_LOGS {
    LogId BIGINT PK
    UserId INT FK
    Action NVARCHAR(100)
    EntityType NVARCHAR(50)
    EntityId INT
    OldValues NVARCHAR(MAX)
    NewValues NVARCHAR(MAX)
    IpAddress NVARCHAR(50)
    Timestamp DATETIME2
}

TABLE LIBRARY_SETTINGS {
    SettingId INT PK
    SettingKey NVARCHAR(100)
    SettingValue NVARCHAR(500)
    Description NVARCHAR(500)
}

// Relationships
FACULTIES one-to-many BATCHES
FACULTIES one-to-many STUDENTS
BATCHES one-to-many STUDENTS
CATEGORIES one-to-many BOOKS
AUTHORS one-to-many BOOKS
PUBLISHERS one-to-many BOOKS
BOOKS one-to-many BOOK_COPIES
BOOKS one-to-many RESERVATIONS
STUDENTS one-to-many ISSUE_TRANSACTIONS
STUDENTS one-to-many RESERVATIONS
BOOK_COPIES one-to-many ISSUE_TRANSACTIONS
USERS one-to-many ISSUE_TRANSACTIONS
USERS one-to-many RETURN_TRANSACTIONS
USERS one-to-many FINE_PAYMENTS
USERS one-to-many AUDIT_LOGS
ISSUE_TRANSACTIONS one-to-one RETURN_TRANSACTIONS
RETURN_TRANSACTIONS one-to-one FINE_PAYMENTS
```
