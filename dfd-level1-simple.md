# Level 1 DFD — Library Management System (Simplified)

```
[Librarian] -> [Login / Auth]: "credentials"
[Login / Auth] -> [Librarian]: "confirm"
[Login / Auth] -> [Users DB]: "verify"

[Librarian] -> [Manage Masters]: "CRUD data"
[Student] -> [Manage Masters]: "register"
[Manage Masters] -> [Librarian]: "confirm"
[Manage Masters] -> [Masters DB]: "read/write"

[Librarian] -> [Issue / Return]: "issue/return request"
[Issue / Return] -> [Librarian]: "receipt"
[Issue / Return] -> [Transactions DB]: "read/write"

[Student] -> [Reservations]: "reserve book"
[Reservations] -> [Reservations DB]: "read/write"

[Librarian] -> [Reports]: "query"
[Reports] -> [Librarian]: "reports"
[Reports] -> [Masters DB]: "read"
[Reports] -> [Transactions DB]: "read"
```
