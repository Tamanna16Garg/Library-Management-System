# Library Management System (LMSystem)

A full-featured **ASP.NET Core MVC** Library Management System built in **C#** with Entity Framework Core and SQL Server LocalDB.

## Features

### Book Module
- **Index (Home/Listing Page)** — View all books with status, and quick actions
- **Book Details** — View BookId, Title, Author, ISBN, PublishedDate, IsAvailable (read-only)
- **Create Book** — Add new books with full validation
- **Edit Book** — Update Title, Author, ISBN, PublishedDate (BookId & IsAvailable protected)
- **Delete Book** — Confirmation prompt before permanent deletion
- **Not Found Page** — Shown for invalid/missing book or borrow records

### Borrow Module
- **Borrow Book** — Process borrowing with borrower name, email, and phone validation
- **Return Book** — Mark borrowed books as returned
- **Book Not Available** — Shown when trying to borrow an unavailable book
- **Book Already Returned** — Shown when trying to return an already returned book

## Getting Started

```bash
cd LMSystem
dotnet restore
dotnet run
```

Open your browser at the URL shown in the terminal (typically `http://localhost:5xxx`).

The database is created automatically on first run with sample books seeded.

## Database Tables

- `Books13` — Book catalog
- `BorrowRecords13` — Borrow/return records with foreign key to Books13
