-- ========================================================================
-- Library Management System - Sample Seed Data
-- ========================================================================

-- ========================================================================
-- USERS
-- ========================================================================
INSERT INTO [dbo].[Users] ([Username], [PasswordHash], [FullName], [Email], [Phone], [Role])
VALUES
    (N'admin', N'admin123', N'System Admin', N'admin@library.edu', N'9999999991', N'Admin');
GO

-- ========================================================================
-- FACULTIES
-- ========================================================================
INSERT INTO [dbo].[Faculties] ([FacultyCode], [FacultyName], [Description])
VALUES
    (N'ENG', N'Engineering',              N'Engineering and Technology programs'),
    (N'SCI', N'Science',                  N'Pure and Applied Sciences'),
    (N'COM', N'Commerce',                 N'Commerce and Business Studies'),
    (N'ART', N'Arts & Humanities',        N'Arts, Languages and Humanities'),
    (N'MED', N'Medical Sciences',         N'Medical and Health Sciences');
GO

-- ========================================================================
-- BATCHES
-- ========================================================================
INSERT INTO [dbo].[Batches] ([BatchCode], [BatchName], [FacultyId], [StartYear], [EndYear])
VALUES
    (N'ENG2024', N'B.Tech 2024-2028',    1, 2024, 2028),
    (N'ENG2023', N'B.Tech 2023-2027',    1, 2023, 2027),
    (N'SCI2024', N'B.Sc 2024-2027',      2, 2024, 2027),
    (N'SCI2023', N'B.Sc 2023-2026',      2, 2023, 2026),
    (N'COM2024', N'B.Com 2024-2027',     3, 2024, 2027),
    (N'ART2024', N'B.A. 2024-2027',      4, 2024, 2027);
GO

-- ========================================================================
-- STUDENTS
-- ========================================================================
INSERT INTO [dbo].[Students] ([StudentCode], [RollNumber], [FirstName], [LastName], [Email], [Phone], [FacultyId], [BatchId])
VALUES
    (N'STU001', N'2024ENG001', N'Aarav',   N'Sharma',    N'aarav@example.com',   N'9000000001', 1, 1),
    (N'STU002', N'2024ENG002', N'Priya',   N'Verma',     N'priya@example.com',   N'9000000002', 1, 1),
    (N'STU003', N'2024ENG003', N'Rohit',   N'Patel',     N'rohit@example.com',   N'9000000003', 1, 1),
    (N'STU004', N'2023ENG001', N'Sneha',   N'Reddy',     N'sneha@example.com',   N'9000000004', 1, 2),
    (N'STU005', N'2024SCI001', N'Ananya',  N'Gupta',     N'ananya@example.com',  N'9000000005', 2, 3),
    (N'STU006', N'2024SCI002', N'Vikram',  N'Joshi',     N'vikram@example.com',  N'9000000006', 2, 3),
    (N'STU007', N'2023SCI001', N'Pooja',   N'Mehta',     N'pooja@example.com',   N'9000000007', 2, 4),
    (N'STU008', N'2024COM001', N'Rahul',   N'Kumar',     N'rahul@example.com',   N'9000000008', 3, 5);
GO

-- ========================================================================
-- CATEGORIES
-- ========================================================================
INSERT INTO [dbo].[Categories] ([CategoryCode], [CategoryName], [Description])
VALUES
    (N'CS',     N'Computer Science',       N'Programming, algorithms, data structures'),
    (N'MATH',   N'Mathematics',            N'Pure and applied mathematics'),
    (N'PHY',    N'Physics',                N'Physics and related sciences'),
    (N'CHEM',   N'Chemistry',              N'Chemistry and related sciences'),
    (N'BIO',    N'Biology',                N'Life sciences and biology'),
    (N'ECO',    N'Economics',              N'Economics and finance'),
    (N'LIT',    N'Literature',             N'Fiction, non-fiction, poetry'),
    (N'REF',    N'Reference',              N'Dictionaries, encyclopedias, handbooks');
GO

-- ========================================================================
-- AUTHORS
-- ========================================================================
INSERT INTO [dbo].[Authors] ([AuthorCode], [FirstName], [LastName], [Biography])
VALUES
    (N'AUTH01', N'Robert',  N'Lafore',       N'Author of programming books.'),
    (N'AUTH02', N'Andrew',  N'Tanenbaum',    N'Computer science professor and author.'),
    (N'AUTH03', N'Herbert', N'Schildt',      N'Author of programming guides.'),
    (N'AUTH04', N'Stephen', N'Hawking',      N'Renowned theoretical physicist.'),
    (N'AUTH05', N'Yuval',   N'Harari',       N'Historian and author.'),
    (N'AUTH06', N'Robert',  N'Kiyosaki',     N'Author of personal finance books.'),
    (N'AUTH07', N'J.K.',    N'Rowling',      N'Author of Harry Potter series.'),
    (N'AUTH08', N'George',  N'Orwell',       N'English novelist and essayist.');
GO

-- ========================================================================
-- PUBLISHERS
-- ========================================================================
INSERT INTO [dbo].[Publishers] ([PublisherCode], [PublisherName], [Address], [Phone], [Email])
VALUES
    (N'PUB01', N'Pearson Education',        N'New York, USA',              N'1800555123', N'contact@pearson.com'),
    (N'PUB02', N'McGraw Hill',              N'New York, USA',              N'1800555124', N'support@mheducation.com'),
    (N'PUB03', N'O Reilly Media',           N'Sebastopol, CA, USA',        N'1800555125', N'info@oreilly.com'),
    (N'PUB04', N'Oxford University Press',  N'Oxford, UK',                 N'1800555126', N'info@oup.com'),
    (N'PUB05', N'Penguin Books',            N'London, UK',                 N'1800555127', N'info@penguin.co.uk'),
    (N'PUB06', N'Bloomsbury Publishing',    N'London, UK',                 N'1800555128', N'info@bloomsbury.com'),
    (N'PUB07', N'MIT Press',                N'Cambridge, MA, USA',         N'1800555129', N'info@mitpress.mit.edu'),
    (N'PUB08', N'Springer',                 N'Berlin, Germany',            N'1800555130', N'info@springer.com');
GO

-- ========================================================================
-- BOOKS
-- ========================================================================
INSERT INTO [dbo].[Books] ([BookCode], [Title], [ISBN], [Edition], [PublicationYear], [CategoryId], [AuthorId], [PublisherId], [PageCount], [Description])
VALUES
    (N'BK001', N'Object-Oriented Programming in C++',   N'978-0672323089', N'4th', 2001, 1, 1, 1, 1012, N'Classic guide to OOP in C++.'),
    (N'BK002', N'Computer Networks',                     N'978-0132126953', N'5th', 2010, 1, 2, 1, 960,   N'Comprehensive coverage of networking.'),
    (N'BK003', N'Java: The Complete Reference',          N'978-1260440249', N'12th', 2021, 1, 3, 2, 1200,  N'Complete guide to Java programming.'),
    (N'BK004', N'A Brief History of Time',               N'978-0553380163', N'1st', 1988, 3, 4, 5, 212,   N'Groundbreaking physics book.'),
    (N'BK005', N'Sapiens: A Brief History of Humankind', N'978-0062316097', N'1st', 2015, 7, 5, 5, 443,   N'History of human civilization.'),
    (N'BK006', N'Rich Dad Poor Dad',                     N'978-1612680194', N'1st', 1997, 6, 6, 5, 207,   N'Personal finance classic.'),
    (N'BK007', N'Harry Potter and the Philosopher Stone',N'978-0747532699', N'1st', 1997, 7, 7, 6, 223,   N'First Harry Potter book.'),
    (N'BK008', N'1984',                                  N'978-0451524935', N'1st', 1949, 7, 8, 5, 328,   N'Dystopian social science fiction.'),
    (N'BK009', N'Data Structures and Algorithms',        N'978-0262033848', N'1st', 2008, 1, 2, 7, 1312,  N'Comprehensive DSA reference.'),
    (N'BK010', N'Introduction to Quantum Mechanics',     N'978-1107189638', N'2nd', 2017, 3, 4, 8, 495,   N'Quantum mechanics textbook.');
GO

-- ========================================================================
-- BOOK COPIES
-- ========================================================================
INSERT INTO [dbo].[BookCopies] ([BookId], [AccessionNumber], [Barcode], [ShelfLocation], [Status], [PurchaseDate], [Price])
VALUES
    (1,  N'ACC001', N'BC001', N'Shelf A-01', N'Available', '2023-01-15', 850.00),
    (1,  N'ACC002', N'BC002', N'Shelf A-01', N'Available', '2023-01-15', 850.00),
    (1,  N'ACC003', N'BC003', N'Shelf A-01', N'Available', '2023-06-20', 850.00),
    (2,  N'ACC004', N'BC004', N'Shelf A-02', N'Available', '2023-01-15', 1200.00),
    (2,  N'ACC005', N'BC005', N'Shelf A-02', N'Issued',    '2023-01-15', 1200.00),
    (3,  N'ACC006', N'BC006', N'Shelf A-03', N'Available', '2023-02-10', 1500.00),
    (3,  N'ACC007', N'BC007', N'Shelf A-03', N'Damaged',   '2023-02-10', 1500.00),
    (4,  N'ACC008', N'BC008', N'Shelf B-01', N'Issued',    '2023-03-05', 450.00),
    (5,  N'ACC009', N'BC009', N'Shelf B-02', N'Available', '2023-04-12', 699.00),
    (5,  N'ACC010', N'BC010', N'Shelf B-02', N'Issued',    '2023-04-12', 699.00),
    (6,  N'ACC011', N'BC011', N'Shelf B-03', N'Available', '2023-05-01', 399.00),
    (7,  N'ACC012', N'BC012', N'Shelf C-01', N'Available', '2023-06-01', 599.00),
    (7,  N'ACC013', N'BC013', N'Shelf C-01', N'Available', '2023-06-01', 599.00),
    (8,  N'ACC014', N'BC014', N'Shelf C-02', N'Issued',    '2023-07-01', 350.00),
    (9,  N'ACC015', N'BC015', N'Shelf A-04', N'Available', '2023-08-15', 2500.00),
    (10, N'ACC016', N'BC016', N'Shelf B-04', N'Lost',      '2023-09-01', 3200.00);
GO

-- ========================================================================
-- ISSUE TRANSACTIONS
-- ========================================================================
INSERT INTO [dbo].[IssueTransactions] ([IssueNumber], [StudentId], [CopyId], [IssueDate], [DueDate], [IssuedByUserId], [Status], [Remarks])
VALUES
    (N'ISS001', 1, 5,   '2025-01-10', '2025-01-24', 2, N'Issued',   N'Issued for semester project'),
    (N'ISS002', 2, 8,   '2025-01-12', '2025-01-26', 2, N'Issued',   NULL),
    (N'ISS003', 3, 10,  '2025-01-15', '2025-01-29', 3, N'Issued',   N'Reference book for assignment'),
    (N'ISS004', 4, 14,  '2025-01-20', '2025-02-03', 2, N'Issued',   NULL),
    (N'ISS005', 1, 3,   '2024-12-01', '2024-12-15', 2, N'Returned', N'Returned on time'),
    (N'ISS006', 5, 7,   '2024-11-15', '2024-11-29', 3, N'Returned', N'Copy damaged, fine collected');
GO

-- ========================================================================
-- RETURN TRANSACTIONS
-- ========================================================================
INSERT INTO [dbo].[ReturnTransactions] ([IssueId], [ReturnDate], [ReceivedByUserId], [FineAmount], [FinePaid], [Remarks])
VALUES
    (5, '2024-12-12', 2, 0,    0, N'Returned within due date'),
    (6, '2024-12-05', 3, 150,  1, N'Book cover damaged - fine collected');
GO

-- ========================================================================
-- FINE PAYMENTS
-- ========================================================================
INSERT INTO [dbo].[FinePayments] ([ReturnId], [Amount], [PaymentDate], [PaymentMode], [ReceivedByUserId], [Remarks])
VALUES
    (2, 150.00, '2024-12-05', N'Cash', 3, N'Damage fine for BookCopies copy ID 7');
GO

-- ========================================================================
-- RESERVATIONS
-- ========================================================================
INSERT INTO [dbo].[Reservations] ([StudentId], [BookId], [ReservationDate], [Status], [ExpiryDate], [Notes])
VALUES
    (5, 9, '2025-01-18', N'Active',    '2025-01-25', N'Needs for project work'),
    (6, 2, '2025-01-19', N'Active',    '2025-01-26', NULL),
    (7, 4, '2025-01-05', N'Fulfilled', '2025-01-12', N'Copy issued'),
    (8, 8, '2024-12-20', N'Expired',   '2024-12-27', N'Student did not collect');
GO

-- ========================================================================
-- LIBRARY SETTINGS
-- ========================================================================
INSERT INTO [dbo].[LibrarySettings] ([SettingKey], [SettingValue], [Description])
VALUES
    (N'LibraryName',            N'College Library',               N'Name of the library'),
    (N'MaxBooksPerStudent',     N'5',                             N'Maximum books a student can borrow'),
    (N'LoanDurationDays',       N'14',                            N'Default loan period in days'),
    (N'FinePerDay',             N'5',                             N'Late fine per day in currency units'),
    (N'MaxReservationDays',     N'7',                             N'Maximum days to hold a reservation'),
    (N'LibraryOpenTime',        N'09:00',                         N'Library opening time'),
    (N'LibraryCloseTime',       N'17:00',                         N'Library closing time');
GO

PRINT 'Seed data inserted successfully.';
GO
