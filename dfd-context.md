# Context Level DFD — Library Management System

```
[Librarian] -> [Library Management System]: "Login Credentials"
[Librarian] -> [Library Management System]: "Book & Member Details"
[Librarian] -> [Library Management System]: "Issue / Return Requests"
[Librarian] -> [Library Management System]: "Report Queries"
[Library Management System] -> [Librarian]: "Dashboard & Reports"
[Library Management System] -> [Librarian]: "Transaction Confirmations"

[Student] -> [Library Management System]: "Registration Details"
[Student] -> [Library Management System]: "Reservation Requests"
[Library Management System] -> [Student]: "Membership Confirmation"

[Library Management System] -> [System Database]: "Save / Update / Delete Data"
[System Database] -> [Library Management System]: "Retrieve Data"
```
