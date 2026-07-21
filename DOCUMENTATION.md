# LMSystem — Library Management System
## Phase 1 Project Documentation

---

## Table of Contents

1. [Project Overview](#1-project-overview)
2. [Technology Stack](#2-technology-stack)
3. [Project Structure](#3-project-structure)
4. [Data Models](#4-data-models)
5. [Database Configuration](#5-database-configuration)
6. [Controllers](#6-controllers)
7. [Views](#7-views)
8. [Security & Validation](#8-security--validation)
9. [Setup & Installation Guide](#9-setup--installation-guide)
10. [Running the Application](#10-running-the-application)
11. [Key Concepts Explained](#11-key-concepts-explained)

---

## 1. Project Overview

LMSystem is a web-based **Library Management System** built for administrators to manage a library's book catalog. Phase 1 covers the complete book management lifecycle including:

- Viewing the full book catalog
- Adding new books
- Editing existing book details
- Deleting books (with confirmation)
- Viewing detailed information about a single book
- Borrowing a book (marks it as unavailable)
- Returning a book (marks it as available again)

The system enforces **security** by protecting sensitive fields from user manipulation, and **data integrity** through server-side and client-side validation.

---

## 2. Technology Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core MVC (.NET 10) |
| Language | C# |
| ORM | Entity Framework Core 9 (Code First) |
| Database | MySQL 8+ |
| MySQL Driver | Pomelo.EntityFrameworkCore.MySql 9.0.0 |
| Frontend Styling | Bootstrap 5.3 |
| Icons | Bootstrap Icons 1.10.5 |
| Client Validation | jQuery Validate + Unobtrusive |
| Package Manager | NuGet |

### NuGet Packages

```xml
<PackageReference Include="Pomelo.EntityFrameworkCore.MySql" Version="9.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="9.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="9.0.0" />
```

---

## 3. Project Structure

```
LMSystem/
├── Controllers/
│   ├── BooksController.cs       # CRUD operations for books
│   └── BorrowController.cs      # Borrow and return operations
│
├── Models/
│   ├── Book.cs                  # Book entity model
│   ├── BorrowRecord.cs          # BorrowRecord entity model
│   └── LibraryContext.cs        # EF Core DbContext + seed data
│
├── Views/
│   ├── _ViewImports.cshtml      # Tag helpers & namespace imports
│   ├── _ViewStart.cshtml        # Default layout assignment
│   ├── Books/
│   │   ├── Index.cshtml         # Book listing page
│   │   ├── Details.cshtml       # Single book detail page
│   │   ├── Create.cshtml        # Add new book form
│   │   ├── Edit.cshtml          # Edit book form
│   │   └── Delete.cshtml        # Delete confirmation page
│   ├── Borrow/
│   │   ├── Create.cshtml        # Borrow book form
│   │   └── Return.cshtml        # Return book confirmation
│   └── Shared/
│       ├── _Layout.cshtml       # Master layout (navbar, footer)
│       ├── _ValidationScriptsPartial.cshtml
│       ├── NotFound.cshtml      # Custom 404 page
│       └── Error.cshtml         # Generic error page
│
├── Migrations/                  # EF Core auto-generated migration files
├── wwwroot/
│   └── css/site.css             # Custom CSS overrides
│
├── appsettings.json             # App configuration & DB connection string
├── Program.cs                   # App entry point, DI registration, routing
└── LMSystem.csproj              # Project file & package references
```

---

## 4. Data Models

### 4.1 Book Model (`Models/Book.cs`)

Represents a book in the library catalog.

| Property | Type | Attributes | Description |
|---|---|---|---|
| `BookId` | `int` | `[BindNever]` | Primary key — auto-generated, never bound from user input |
| `Title` | `string?` | `[Required]` `[StringLength(100)]` | Book title, max 100 chars |
| `Author` | `string?` | `[Required]` `[StringLength(100)]` | Author name, max 100 chars |
| `ISBN` | `string?` | `[Required]` `[RegularExpression]` | Format: `XXX-XXXXXXXXXX` |
| `PublishedDate` | `DateTime` | `[Required]` `[DataType(Date)]` | Publication date |
| `IsAvailable` | `bool` | `[BindNever]` | Availability flag — controlled by app logic only, defaults to `true` |
| `BorrowRecords` | `ICollection<BorrowRecord>?` | `[BindNever]` | Navigation property — list of borrow history |

```csharp
public class Book
{
    [BindNever]
    public int BookId { get; set; }

    [Required(ErrorMessage = "The Title field is required.")]
    [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
    public string? Title { get; set; }

    [Required(ErrorMessage = "The Author field is required.")]
    [StringLength(100, ErrorMessage = "Author name cannot exceed 100 characters.")]
    public string? Author { get; set; }

    [Required(ErrorMessage = "The ISBN field is required.")]
    [RegularExpression(@"^\d{3}-\d{10}$", ErrorMessage = "ISBN must be in the format XXX-XXXXXXXXXX.")]
    public string? ISBN { get; set; }

    [Required(ErrorMessage = "The Published Date field is required.")]
    [DataType(DataType.Date)]
    [Display(Name = "Published Date")]
    public DateTime PublishedDate { get; set; }

    [BindNever]
    [Display(Name = "Available")]
    public bool IsAvailable { get; set; } = true;

    [BindNever]
    public ICollection<BorrowRecord>? BorrowRecords { get; set; }
}
```

---

### 4.2 BorrowRecord Model (`Models/BorrowRecord.cs`)

Tracks every borrow and return transaction for a book.

| Property | Type | Attributes | Description |
|---|---|---|---|
| `BorrowRecordId` | `int` | `[Key]` | Primary key |
| `BookId` | `int` | `[Required]` | Foreign key linking to `Book` |
| `BorrowerName` | `string?` | `[Required]` | Full name of borrower |
| `BorrowerEmail` | `string?` | `[Required]` `[EmailAddress]` | Valid email address |
| `Phone` | `string?` | `[Required]` `[Phone]` | Valid phone number |
| `BorrowDate` | `DateTime` | `[BindNever]` | Auto-set to `DateTime.UtcNow` on creation |
| `ReturnDate` | `DateTime?` | — | Null while borrowed; set when returned |
| `Book` | `Book?` | `[BindNever]` | Navigation property back to `Book` |

---

### 4.3 Entity Relationship

```
Book (1) ──────────── (Many) BorrowRecord
  BookId (PK)              BorrowRecordId (PK)
  Title                    BookId (FK)
  Author                   BorrowerName
  ISBN                     BorrowerEmail
  PublishedDate            Phone
  IsAvailable              BorrowDate
  BorrowRecords []         ReturnDate
                           Book (nav)
```

---

## 5. Database Configuration

### 5.1 DbContext (`Models/LibraryContext.cs`)

`LibraryContext` inherits from `DbContext` and defines the two database tables:

```csharp
public DbSet<Book> Books { get; set; }
public DbSet<BorrowRecord> BorrowRecords { get; set; }
```

The `OnModelCreating` method seeds 4 initial books into the `Books` table when migrations are applied.

### 5.2 Connection String (`appsettings.json`)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=LMSystem;User=root;Password=yourpassword;"
  }
}
```

> Replace `yourpassword` with your actual MySQL root password.

### 5.3 Registration (`Program.cs`)

```csharp
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<LibraryContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
```

`ServerVersion.AutoDetect` automatically detects the MySQL server version at runtime.

### 5.4 Migrations

EF Core Code First migrations are used to create and update the database schema.

```bash
dotnet ef migrations add InitialCreate   # generates migration file
dotnet ef database update                # applies migration, creates DB + tables
```

---

## 6. Controllers

### 6.1 BooksController (`Controllers/BooksController.cs`)

Handles all CRUD operations for the `Book` model.

| Action | HTTP | Route | Description |
|---|---|---|---|
| `Index` | GET | `/Books` | Lists all books with borrow status |
| `Details` | GET | `/Books/Details/{id}` | Shows full detail of one book |
| `Create` | GET | `/Books/Create` | Renders the add book form |
| `Create` | POST | `/Books/Create` | Saves a new book |
| `Edit` | GET | `/Books/Edit/{id}` | Renders the edit form pre-filled |
| `Edit` | POST | `/Books/Edit/{id}` | Saves updated book fields |
| `Delete` | GET | `/Books/Delete/{id}` | Shows delete confirmation page |
| `Delete` | POST | `/Books/Delete/{id}` | Permanently removes the book |

**Key design decisions:**
- All actions are `async` using `Task<IActionResult>` for scalable non-blocking I/O
- `AsNoTracking()` is used on read-only queries for better performance
- The POST Edit action manually maps only editable fields (`Title`, `Author`, `ISBN`, `PublishedDate`) onto the existing entity — `BookId` and `IsAvailable` are never touched
- All actions are wrapped in `try/catch` with meaningful `TempData` error messages
- `[ValidateAntiForgeryToken]` is applied to all POST actions to prevent CSRF attacks

---

### 6.2 BorrowController (`Controllers/BorrowController.cs`)

Handles borrowing and returning books.

| Action | HTTP | Route | Description |
|---|---|---|---|
| `Create` | GET | `/Borrow/Create?bookId={id}` | Shows borrow form for a specific book |
| `Create` | POST | `/Borrow/Create` | Creates a BorrowRecord, sets `IsAvailable = false` |
| `Return` | GET | `/Borrow/Return?borrowRecordId={id}` | Shows return confirmation |
| `Return` | POST | `/Borrow/Return` | Sets `ReturnDate`, sets `IsAvailable = true` |

**Availability logic:**
- When a book is **borrowed** → `book.IsAvailable = false`
- When a book is **returned** → `book.IsAvailable = true`, `record.ReturnDate = DateTime.UtcNow`

---

## 7. Views

### 7.1 Layout (`Views/Shared/_Layout.cshtml`)

The master layout used by all pages. Provides:
- Dark Bootstrap navbar with links to **Books** and **Add Book**
- A `@RenderBody()` placeholder for page content
- A dark footer with copyright year
- CDN links for Bootstrap 5.3, Bootstrap Icons, jQuery, and jQuery Validate

### 7.2 Books Views

| View | Purpose |
|---|---|
| `Index.cshtml` | Table of all books with availability badge and action buttons (Details, Edit, Delete, Borrow/Return) |
| `Details.cshtml` | Card showing all book fields including a cover image fetched from OpenLibrary API |
| `Create.cshtml` | Form with fields for Title, Author, ISBN, Published Date. BookId and IsAvailable are excluded |
| `Edit.cshtml` | Same fields as Create, pre-populated. Has a hidden `BookId` field for the route |
| `Delete.cshtml` | Confirmation card showing book details before permanent deletion |

### 7.3 Borrow Views

| View | Purpose |
|---|---|
| `Create.cshtml` | Form to enter borrower details (name, email, phone). Book info shown as read-only alert |
| `Return.cshtml` | Confirmation page showing borrower name, email, and borrow date before confirming return |

### 7.4 Shared Views

| View | Purpose |
|---|---|
| `NotFound.cshtml` | Displayed when a book or record ID doesn't exist |
| `Error.cshtml` | Displayed on unexpected server errors |

---

## 8. Security & Validation

### 8.1 `[BindNever]` Attribute

Prevents specific model properties from being populated by incoming HTTP request data (form fields, query strings, etc.).

**Used on:**
- `Book.BookId` — prevents users from forging a different ID
- `Book.IsAvailable` — prevents users from manipulating availability via the form
- `Book.BorrowRecords` — navigation property, never comes from user input
- `BorrowRecord.BorrowDate` — always set by server to `DateTime.UtcNow`
- `BorrowRecord.Book` — navigation property

**Why it matters:** Without `[BindNever]`, a malicious user could craft an HTTP request that sets `IsAvailable = false` on any book, or change a `BookId` to overwrite a different record. This is called an **over-posting attack**.

### 8.2 `[ValidateAntiForgeryToken]`

Applied to all POST actions. ASP.NET Core injects a hidden anti-forgery token into every form (`<form asp-action="...">`) and validates it on submission. This prevents **Cross-Site Request Forgery (CSRF)** attacks.

### 8.3 Data Annotations (Validation)

| Annotation | Applied To | Purpose |
|---|---|---|
| `[Required]` | Title, Author, ISBN, PublishedDate, BorrowerName, BorrowerEmail, Phone | Ensures field is not empty |
| `[StringLength(100)]` | Title, Author | Caps input length at 100 characters |
| `[RegularExpression]` | ISBN | Enforces `XXX-XXXXXXXXXX` format |
| `[EmailAddress]` | BorrowerEmail | Validates proper email format |
| `[Phone]` | Phone | Validates phone number format |
| `[DataType(DataType.Date)]` | PublishedDate | Renders as a date picker in the browser |

### 8.4 Edit Action — Manual Field Mapping

The POST Edit action deliberately copies only safe fields from the submitted form onto the tracked entity:

```csharp
existingBook.Title = book.Title;
existingBook.Author = book.Author;
existingBook.ISBN = book.ISBN;
existingBook.PublishedDate = book.PublishedDate;
// IsAvailable and BookId are never touched here
```

This ensures `IsAvailable` can never be changed through the edit form even if `[BindNever]` were removed.

---

## 9. Setup & Installation Guide

### Prerequisites

| Tool | Version | Install Command |
|---|---|---|
| .NET SDK | 10.0 | `brew install --cask dotnet-sdk` |
| MySQL | 8.0+ | `brew install mysql` |
| EF Core CLI | Latest | `dotnet tool install --global dotnet-ef` |

### Step-by-step

**1. Install .NET SDK**
```bash
HOMEBREW_NO_AUTO_UPDATE=1 brew install --cask dotnet-sdk
dotnet --version  # verify
```

**2. Install MySQL and set root password**
```bash
brew install mysql
brew services start mysql
mysql_secure_installation  # follow prompts to set root password
```

**3. Update the connection string**

Open `appsettings.json` and set your MySQL password:
```json
"DefaultConnection": "Server=localhost;Port=3306;Database=LMSystem;User=root;Password=YOUR_PASSWORD;"
```

**4. Install EF Core CLI and add to PATH**
```bash
dotnet tool install --global dotnet-ef
export PATH="$PATH:$HOME/.dotnet/tools"
echo 'export PATH="$PATH:$HOME/.dotnet/tools"' >> ~/.zshrc
source ~/.zshrc
```

**5. Restore packages**
```bash
dotnet restore
```

**6. Run migrations (creates DB + tables + seed data)**
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

**7. Start the application**
```bash
dotnet run
```

Open `http://localhost:5000` in your browser.

---

## 10. Running the Application

### Start
```bash
cd /path/to/LibMgt
dotnet run
```

### Stop
Press `Ctrl+C` in the terminal.

### Available Routes

| URL | Page |
|---|---|
| `http://localhost:5000/` | Book listing (Index) |
| `http://localhost:5000/Books/Create` | Add new book |
| `http://localhost:5000/Books/Details/{id}` | Book details |
| `http://localhost:5000/Books/Edit/{id}` | Edit book |
| `http://localhost:5000/Books/Delete/{id}` | Delete confirmation |
| `http://localhost:5000/Borrow/Create?bookId={id}` | Borrow a book |
| `http://localhost:5000/Borrow/Return?borrowRecordId={id}` | Return a book |

---

## 11. Key Concepts Explained

### Code First Approach
The database schema is derived from C# model classes. You write the models first, then EF Core generates the SQL to create the tables. No manual SQL required.

### Dependency Injection
`LibraryContext` is registered in `Program.cs` and injected into controllers via the constructor:
```csharp
public BooksController(LibraryContext context)
{
    _context = context;
}
```
ASP.NET Core's built-in DI container manages the lifetime of the context (scoped per HTTP request).

### Async/Await Pattern
All database calls use async methods (`ToListAsync`, `FindAsync`, `SaveChangesAsync`) to avoid blocking server threads while waiting for the database, which improves performance under concurrent load.

### TempData
Used to pass one-time success or error messages across redirects:
```csharp
TempData["SuccessMessage"] = "Book added successfully.";
return RedirectToAction(nameof(Index));
```
The message is displayed once on the next page load and then discarded.

### Navigation Properties
EF Core uses navigation properties to represent relationships between tables:
```csharp
// In Book — one book has many BorrowRecords
public ICollection<BorrowRecord>? BorrowRecords { get; set; }

// In BorrowRecord — each record belongs to one Book
public Book? Book { get; set; }
```
`.Include(b => b.BorrowRecords)` in the controller tells EF Core to JOIN and load the related records in the same query.

---

*Documentation generated for LMSystem Phase 1 — July 2026*
