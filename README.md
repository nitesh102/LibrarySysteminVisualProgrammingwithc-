# Library Management System

A Windows Forms (WinForms) application built with C# and .NET 10 for managing physical library operations — books, members, issue/return transactions, fines, and reservations.

## Features

- **Dashboard** — Summary cards (Total Books, Members, Issued, Overdue) + recent activity log
- **Reference Data** — Faculties, Batches, Students, Categories, Authors, Publishers
- **Library Assets** — Books (with ISBN, edition, category), Book Copies (with barcode, shelf location, status tracking)
- **Transactions** — Issue Book, Return Book, Fine Payments (unpaid fines), Reservations
- **Users & Security** — Role-based login (Admin/Librarian/Staff), PBKDF2 password hashing with automatic legacy upgrade
- **Audit Logging** — Database triggers capture all table changes
- **Validation** — 3-layer: real-time KeyPress blocking, submit-time checks, database constraints

## Tech Stack

| Layer      | Technology                              |
|------------|-----------------------------------------|
| UI         | Windows Forms (.NET 10)                 |
| Language   | C#                                      |
| Data       | ADO.NET via Microsoft.Data.SqlClient    |
| Database   | SQL Server 2022 / SQL Server Express    |
| Auth       | PBKDF2 with SHA-256 (100k iterations)   |

## Database

- **15 tables** in 3NF: Faculties, Batches, Students, Categories, Authors, Publishers, Books, BookCopies, Users, IssueTransactions, ReturnTransactions, FinePayments, Reservations, LibrarySettings, AuditLogs
- **15 triggers** (INSTEAD OF INSERT + AFTER UPDATE for `UpdatedDate`)
- **24+ indexes** on FK and search columns
- **No stored procedures** — all SQL is inline, parameterized, in C# code-behind
- Connection: `Data Source=LAPTOP-LORB2OCR\SQLEXPRESS;Initial Catalog=LibaryDB;Integrated Security=True;Encrypt=False`

## Architecture

The application follows a traditional 3-tier pattern:

```
[UI Layer]       → Windows Forms with sidebar navigation (220px)
[Business Layer] → Code-behind in each form (validation, state management)
[Data Layer]     → ADO.NET via DatabaseHelper static class
```

Key design elements:
- **SidebarControl** — Static `NavigationRequested` event opens child forms as modal dialogs
- **Theme.cs** — Centralized UI styling, placeholder text, and validation helpers
- **`_loading` flag** — Prevents auto-population of fields on form load (all forms start empty)
- **`_isNew` / `_editingId` / `_isAdding`** — State management pattern in every CRUD form

## Screenshots

| Login | Dashboard |
|-------|-----------|
| ![Login](screenshots/login.png) | ![Dashboard](screenshots/dashboard.png) |

*(Screenshots folder not yet created)*

## Getting Started

### Prerequisites

- Windows 10/11
- .NET 10 SDK
- SQL Server 2022 or SQL Server Express

### Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/library-management-system.git
   ```

2. **Create the database**
   - Open SQL Server Management Studio
   - Create a database named `LibaryDB`
   - Run the SQL scripts from `Database/` folder (located in the project directory)

3. **Update connection string** (if your server differs)
   - Edit `Libary Managemenrt system/DatabaseHelper.cs`
   - Change `Data Source` to match your SQL Server instance

4. **Build and run**
   ```bash
   cd "Libary Managemenrt system"
   dotnet build
   dotnet run
   ```

### Default Login

| Username | Password | Role  |
|----------|----------|-------|
| admin    | admin    | Admin |

*(Change immediately after first login)*

## Usage

The sidebar on the left organizes all modules:

- **Dashboard** — Summary statistics and recent activity
- **Faculties / Batches / Students** — Academic structure
- **Categories / Authors / Publishers** — Book metadata
- **Books / Book Copies** — Library inventory
- **Issue Book / Return Book / Reservations** — Daily operations
- **Fine Payments** — Manage unpaid fines on returns
- **Audit Logs** — View all database changes (read-only)
- **Library Settings** — Key-value configuration (fine rate, loan period, etc.)

### Common Operations

Every management form follows the same pattern:
1. **Search** — Type in the search box and click the search button
2. **Add** — Click Add, fill fields, click Save
3. **Edit** — Select a row, click Edit, modify fields, click Save
4. **Delete** — Select a row, click Delete, confirm
5. **Cancel** — Discard current add/edit operation

### Validation Rules

| Field Type      | Rule                                         |
|-----------------|----------------------------------------------|
| Name fields     | Letters and spaces only (blocked at KeyPress)|
| Code fields     | Alphanumeric (no validation on input)        |
| Phone           | Digits only, max 10                          |
| Year            | Digits only, range 1900–2100                 |
| ISBN            | 10 or 13 digits (hyphens stripped)           |
| Price / Amount  | Positive decimal                             |
| Email           | Validated format (optional fields)           |

## Project Structure

```
Library Management System/
├── Program.cs                     # Entry point
├── LoginForm.cs                   # Authentication
├── Dashboard.cs                   # Main hub with stats
├── SidebarControl.cs              # Navigation user control
├── Theme.cs                       # UI styling + validation helpers
├── DatabaseHelper.cs              # ADO.NET connection + helpers
├── Database/                      # SQL scripts for DB creation
├── *Form.cs                       # 15 management forms
│   ├── FacultiesForm.cs
│   ├── BatchesForm.cs
│   ├── StudentsForm.cs
│   ├── CategoriesForm.cs
│   ├── AuthorsForm.cs
│   ├── PublishersForm.cs
│   ├── BooksForm.cs
│   ├── BookCopiesForm.cs
│   ├── UsersForm.cs               # Read-only (managed via DB)
│   ├── IssueTransactionsForm.cs
│   ├── ReturnTransactionsForm.cs
│   ├── FinePaymentsForm.cs
│   ├── ReservationsForm.cs
│   ├── LibrarySettingsForm.cs
│   └── AuditLogsForm.cs           # Read-only
├── user-manual.txt                # End-user documentation
├── project-flow.txt               # Developer code explanation
├── database.txt                   # Database schema documentation
└── README.md                      # This file
```

## Documentation

Three documentation files are maintained alongside the code:

| File              | Audience    | Content                                    |
|-------------------|-------------|--------------------------------------------|
| `user-manual.txt` | End users   | Step-by-step guide for all operations      |
| `project-flow.txt`| Developers  | Architecture, code patterns, form-by-form  |
| `database.txt`    | DBAs        | Schema, triggers, indexes, seed data       |

## License

This project is licensed under the MIT License — see the [LICENSE](LICENSE) file for details.
