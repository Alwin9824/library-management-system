# 📚 Library Management System

A full-stack **ASP.NET Core MVC** web application for managing a library's books, students, librarians, borrowing records, and publications (newspapers & magazines).

Built with **.NET 9**, **Entity Framework Core**, and **Bootstrap 5** — supports both **SQLite** (default, zero-config) and **MySQL**.

---

## ✨ Features

| Module | Capabilities |
|---|---|
| 🔐 **Login / Logout** | Admin authentication with form validation |
| 🏠 **Home** | Featured books, library announcements |
| 📖 **Books** | Full CRUD · Search by title, author, ISBN · Pagination |
| 🎓 **Students** | Full CRUD · Search by name, email, phone · Pagination |
| 🧑‍💼 **Librarians** | Full CRUD · Search by name, phone · Pagination |
| 📰 **Newspapers** | Full CRUD · Search · Pagination · Availability tracking |
| 📕 **Magazines** | Full CRUD · Search · Pagination · Availability tracking |
| 🔄 **Borrow / Return** | Borrow a book, record borrower details, return with one click |
| 📊 **Dashboard** | Live counts — Students, Books, Librarians, Borrowings, Publications |

---

## 🛠️ Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core MVC (.NET 9) |
| ORM | Entity Framework Core 9 |
| Database | SQLite *(default)* / MySQL |
| UI | Bootstrap 5.3 + Bootstrap Icons |
| Language | C# 13 |

---

## 🚀 Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Git

### 1. Clone the repo

```bash
git clone https://github.com/<your-username>/LibMgt.git
cd LibMgt/LibMgt
```

### 2. Configure the database

The project runs on **SQLite by default** — no extra setup needed.

To switch to **MySQL**, open `appsettings.json` and set:

```json
{
  "DatabaseProvider": "MySQL",
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=LMSystem;User=root;Password=YOUR_PASSWORD;"
  }
}
```

> **Never commit real credentials.** Copy `.env.example` to `appsettings.Development.json` and put your secrets there — it is gitignored.

### 3. Run the app

```bash
dotnet run
```

The app will:
1. Automatically create and migrate the database on first startup
2. Seed sample data (books, students, librarians)
3. Start on `http://localhost:5000`

### 4. Login

| Username | Password |
|---|---|
| `admin` | `admin123` |

> Credentials are defined in `LoginController.cs`. Change them before deploying.

---

## 📁 Project Structure

```
LibMgt/
├── Controllers/
│   ├── BooksController.cs          # Books CRUD + search + pagination
│   ├── BorrowController.cs         # Borrow & return flow
│   ├── DashboardController.cs      # Dashboard stats
│   ├── HomeController.cs           # Home/landing page
│   ├── LibrarianController.cs      # Librarians CRUD + search + pagination
│   ├── LoginController.cs          # Auth
│   ├── PublicationsController.cs   # Newspapers & Magazines (shared controller)
│   └── StudentController.cs        # Students CRUD + search + pagination
├── Models/
│   ├── Book.cs
│   ├── BorrowRecord.cs
│   ├── DashboardModel.cs
│   ├── LibrarianModel.cs
│   ├── LibraryContext.cs           # EF Core DbContext
│   ├── LoginModel.cs
│   ├── Publication.cs              # Shared model for Newspaper & Magazine
│   ├── StudentModel.cs
│   ├── BookListViewModel.cs        # Pagination + search VM
│   ├── StudentIndexViewModel.cs
│   └── LibrarianIndexViewModel.cs
├── Views/
│   ├── Books/
│   ├── Borrow/
│   ├── Dashboard/
│   ├── Home/
│   ├── Librarian/
│   ├── Login/
│   ├── Publications/
│   ├── Student/
│   └── Shared/
│       └── _Layout.cshtml          # Navbar, footer
├── Migrations/                     # EF Core migrations
├── wwwroot/
│   └── css/site.css                # Light theme stylesheet
├── appsettings.json                # App config (DB provider)
├── .env.example                    # Template for local secrets
└── Program.cs                      # App bootstrap + auto-migration
```

---

## 🗃️ Database Schema

```
Books            → BookId, Title, Author, ISBN, PublishedDate, IsAvailable
BorrowRecords    → BorrowRecordId, BookId (FK), BorrowerName, BorrowerEmail, Phone, BorrowDate, ReturnDate
Students         → StudentId, StudentName, Email, Phone
Librarians       → LibrarianId, Name, Age, Phone
Publications     → Id, Title, Publisher, PublishedDate, Type (0=Newspaper / 1=Magazine), IsAvailable
```

---

## 🔮 Future Scope

- **User Roles** — Admin, Librarian, Student access levels
- **Borrowing History** — Full transaction log with renewal counts
- **Fines & Penalties** — Auto-calculate late fees
- **Email Notifications** — Due date reminders
- **Analytics** — Charts for most borrowed books, late returns

---

## 📄 License

This project is for educational purposes.
