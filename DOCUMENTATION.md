# LMSystem — Library Management System
## Project Documentation (Phase 1 & Phase 2)

---

## Table of Contents

1. [Project Overview](#1-project-overview)
2. [Technology Stack](#2-technology-stack)
3. [Project Structure](#3-project-structure)
4. [Data Models](#4-data-models)
5. [ViewModels](#5-viewmodels)
6. [Database Configuration](#6-database-configuration)
7. [Controllers](#7-controllers)
8. [Views](#8-views)
9. [Security & Validation](#9-security--validation)
10. [Dark Theme & UI](#10-dark-theme--ui)
11. [Secret Management](#11-secret-management)
12. [Setup & Installation Guide](#12-setup--installation-guide)
13. [Running the Application](#13-running-the-application)
14. [Key Concepts Explained](#14-key-concepts-explained)
15. [Phase Changelog](#15-phase-changelog)

---

## 1. Project Overview

LMSystem is a web-based **Library Management System** built for administrators to manage a library's book catalog and borrowing activity.

### Phase 1 — Book Management
- View the full book catalog
- Add new books to the catalog
- Edit existing book details
- Delete books with a confirmation prompt
- View detailed information about a single book
- Custom error pages for Not Found and server errors

### Phase 2 — Borrow & Return Module + UI Overhaul
- Borrow a book — collects borrower name, email, phone; marks book as unavailable
- Return a book — sets return date, marks book as available again
- Handle edge cases: Book Not Available, Book Already Returned
- ViewModels introduced for clean separation between forms and domain models
- Full dark theme UI with CSS custom properties
- Search bar on the Books listing page (filter by title, author, or ISBN)
- Secrets moved out of source control (`appsettings.Development.json` gitignored)

---

## 2. Technology Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core MVC (.NET 10) |
| Language | C# |
| ORM | Entity Framework Core 9 (Code First) |
| Database | MySQL 8+ |
| MySQL Driver | Pomelo.EntityFrameworkCore.MySql 9.0.0 |
| Frontend Styling | Bootstrap 5.3 (dark theme) |
| Icons | Bootstrap Icons 1.10.5 |
| Client Validation | jQuery Validate + Unobtrusive (CDN) |
| Package Manager | NuGet |

### NuGet Packages (`LMSystem.csproj`)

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
│   ├── BooksController.cs        # CRUD + search for books
│   └── BorrowController.cs       # Borrow and return operations
│
├── Models/
│   ├── Book.cs                   # Book entity model
│   ├── BorrowRecord.cs           # BorrowRecord entity model
│   └── LibraryContext.cs         # EF Core DbContext + seed data
│
├── ViewModels/                   # Phase 2 — form-specific models
│   ├── BorrowViewModel.cs        # Data collected when borrowing
│   └── ReturnViewModel.cs        # Data shown on return confirmation
│
├── Views/
│   ├── _ViewImports.cshtml       # Tag helpers & namespace imports
│   ├── _ViewStart.cshtml         # Default layout assignment
│   ├── Books/
│   │   ├── Index.cshtml          # Book listing + search bar
│   │   ├── Details.cshtml        # Single book detail page
│   │   ├── Create.cshtml         # Add new book form
│   │   ├── Edit.cshtml           # Edit book form
│   │   └── Delete.cshtml         # Delete confirmation page
│   ├── Borrow/
│   │   ├── Create.cshtml         # Borrow book form (uses BorrowViewModel)
│   │   └── Return.cshtml         # Return confirmation (uses ReturnViewModel)
│   └── Shared/
│       ├── _Layout.cshtml        # Master dark theme layout
│       ├── _ValidationScriptsPartial.cshtml
│       ├── NotFound.cshtml       # Book/record not found
│       ├── Error.cshtml          # Generic server error
│       ├── NotAvailable.cshtml   # Book already borrowed
│       └── AlreadyReturned.cshtml # Book already returned
│
├── Migrations/                   # EF Core auto-generated migration files
├── Properties/
│   └── launchSettings.json       # Sets ASPNETCORE_ENVIRONMENT=Development
├── wwwroot/
│   └── css/site.css              # Full dark theme CSS
│
├── appsettings.json              # Committed — placeholder password
├── appsettings.Development.json  # Gitignored — real password lives here
├── .env.example                  # Template for contributors
├── .gitignore                    # Excludes bin, obj, secrets
├── Program.cs                    # App entry point, DI, routing
└── LMSystem.csproj               # Project file & NuGet references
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
| `IsAvailable` | `bool` | `[BindNever]` | Availability flag — controlled only by app logic, defaults to `true` |
| `BorrowRecords` | `ICollection<BorrowRecord>?` | `[BindNever]` | Navigation property — borrow history |

### 4.2 BorrowRecord Model (`Models/BorrowRecord.cs`)

Tracks every borrow and return transaction.

| Property | Type | Attributes | Description |
|---|---|---|---|
| `BorrowRecordId` | `int` | `[Key]` | Primary key |
| `BookId` | `int` | `[Required]` | Foreign key → `Book` |
| `BorrowerName` | `string?` | `[Required]` | Full name of borrower |
| `BorrowerEmail` | `string?` | `[Required]` `[EmailAddress]` | Valid email address |
| `Phone` | `string?` | `[Required]` `[Phone]` | Valid phone number |
| `BorrowDate` | `DateTime` | `[BindNever]` | Auto-set to `DateTime.UtcNow` on creation |
| `ReturnDate` | `DateTime?` | — | `null` while borrowed; set when returned |
| `Book` | `Book?` | `[BindNever]` | Navigation property back to `Book` |

### 4.3 Entity Relationship

```
Book (1) ──────────────────── (Many) BorrowRecord
  BookId (PK)                       BorrowRecordId (PK)
  Title                             BookId (FK → Book.BookId)
  Author                            BorrowerName
  ISBN                              BorrowerEmail
  PublishedDate                     Phone
  IsAvailable                       BorrowDate
  BorrowRecords (nav) []            ReturnDate
                                    Book (nav)
```

---

## 5. ViewModels

Introduced in Phase 2. ViewModels separate what the **form needs** from what the **database entity contains**, preventing over-posting and keeping validation focused.

### 5.1 BorrowViewModel (`ViewModels/BorrowViewModel.cs`)

Used by the Borrow Create form. Contains only the fields collected from the borrower.

| Property | Type | Attributes | Description |
|---|---|---|---|
| `BookId` | `int` | `[Required]` | Identifies which book is being borrowed (hidden field) |
| `BookTitle` | `string?` | `[BindNever]` | Read-only display — populated by server, never from form |
| `BorrowerName` | `string?` | `[Required]` `[StringLength(100)]` | Full name |
| `BorrowerEmail` | `string?` | `[Required]` `[EmailAddress]` | Email address |
| `Phone` | `string?` | `[Required]` `[Phone]` | Phone number |

### 5.2 ReturnViewModel (`ViewModels/ReturnViewModel.cs`)

Used by the Return confirmation page. Contains only display data and the record ID.

| Property | Type | Attributes | Description |
|---|---|---|---|
| `BorrowRecordId` | `int` | `[Required]` | Identifies the record being returned (hidden field) |
| `BookTitle` | `string?` | `[BindNever]` | Display only — set by server |
| `BorrowerName` | `string?` | `[BindNever]` | Display only — set by server |
| `BorrowDate` | `DateTime?` | `[BindNever]` | Display only — set by server |

---

## 6. Database Configuration

### 6.1 DbContext (`Models/LibraryContext.cs`)

`LibraryContext` inherits from `DbContext` and maps two tables:

```csharp
public DbSet<Book> Books { get; set; }
public DbSet<BorrowRecord> BorrowRecords { get; set; }
```

`OnModelCreating` seeds 4 initial books when migrations are first applied.

### 6.2 Connection String

**`appsettings.json`** — committed to git with a placeholder:
```json
"DefaultConnection": "Server=localhost;Port=3306;Database=LMSystem;User=root;Password=CHANGE_ME;"
```

**`appsettings.Development.json`** — gitignored, holds the real password:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=LMSystem;User=root;Password=YOUR_REAL_PASSWORD;"
  }
}
```

ASP.NET Core merges these files at startup. The Development file wins when `ASPNETCORE_ENVIRONMENT=Development`, which is set automatically by `launchSettings.json` during `dotnet run`.

### 6.3 Registration (`Program.cs`)

```csharp
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<LibraryContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
```

`ServerVersion.AutoDetect` queries the server version at startup so no hardcoding is needed.

### 6.4 Migrations

```bash
dotnet ef migrations add InitialCreate   # generates Migrations/ files
dotnet ef database update                # creates DB, tables, seed data
```

---

## 7. Controllers

### 7.1 BooksController (`Controllers/BooksController.cs`)

Handles all CRUD operations and search for the `Book` model.

| Action | HTTP | Route | Description |
|---|---|---|---|
| `Index` | GET | `/Books?search=` | Lists all books; optional search term filters by title, author, ISBN |
| `Details` | GET | `/Books/Details/{id}` | Shows full detail of one book |
| `Create` | GET | `/Books/Create` | Renders the add book form |
| `Create` | POST | `/Books/Create` | Saves a new book |
| `Edit` | GET | `/Books/Edit/{id}` | Renders the edit form pre-filled |
| `Edit` | POST | `/Books/Edit/{id}` | Saves updated fields only |
| `Delete` | GET | `/Books/Delete/{id}` | Shows delete confirmation page |
| `DeleteConfirmed` | POST | `/Books/Delete/{id}` | Permanently removes the book |

**Search implementation:**
```csharp
public async Task<IActionResult> Index(string? search)
{
    ViewData["Search"] = search;
    var query = _context.Books.Include(b => b.BorrowRecords).AsNoTracking();

    if (!string.IsNullOrWhiteSpace(search))
    {
        var term = search.Trim().ToLower();
        query = query.Where(b =>
            b.Title!.ToLower().Contains(term) ||
            b.Author!.ToLower().Contains(term) ||
            b.ISBN!.ToLower().Contains(term));
    }
    return View(await query.ToListAsync());
}
```

**Key design decisions:**
- `AsNoTracking()` on all read-only queries — no change tracking overhead
- POST Edit manually copies only `Title`, `Author`, `ISBN`, `PublishedDate` — `IsAvailable` and `BookId` are never touched
- All actions wrapped in `try/catch` with `TempData` error messages
- `[ValidateAntiForgeryToken]` on every POST

---

### 7.2 BorrowController (`Controllers/BorrowController.cs`)

Manages the full borrow and return lifecycle using ViewModels.

| Action | HTTP | Route | Description |
|---|---|---|---|
| `Create` | GET | `/Borrow/Create?bookId={id}` | Shows borrow form; redirects to `NotAvailable` if book is borrowed |
| `Create` | POST | `/Borrow/Create` | Creates `BorrowRecord`, sets `book.IsAvailable = false` |
| `Return` | GET | `/Borrow/Return?borrowRecordId={id}` | Shows return confirmation; redirects to `AlreadyReturned` if already returned |
| `Return` | POST | `/Borrow/Return` | Sets `ReturnDate = DateTime.UtcNow`, sets `book.IsAvailable = true` |

**Availability state machine:**

```
[Available] ──── Borrow ────► [Borrowed]
                                  │
                               Return
                                  │
                              [Available]
```

**Edge cases handled:**
- `bookId` not provided → `NotFound`
- Book not found in DB → `NotFound`
- Book already borrowed when trying to borrow → `NotAvailable`
- Borrow record not found → `NotFound`
- Book already returned when trying to return → `AlreadyReturned`

---

## 8. Views

### 8.1 Layout (`Views/Shared/_Layout.cshtml`)

Master layout for all pages. Key features:
- `<html data-bs-theme="dark">` enables Bootstrap's native dark mode for all components
- Dark navbar with brand logo and links to **Books** and **Add Book**
- `@RenderBody()` container with `py-4` padding
- Dark footer with dynamic copyright year
- CDN scripts: Bootstrap 5.3, Bootstrap Icons 1.10.5, jQuery 3.7.1, jQuery Validate
- `@RenderSection("Scripts", required: false)` for per-page validation scripts

### 8.2 Books Views

| View | Model | Description |
|---|---|---|
| `Index.cshtml` | `IEnumerable<Book>` | Table of all books with search bar, availability badges, and action buttons |
| `Details.cshtml` | `Book` | Card layout with cover image (OpenLibrary API), all book fields, Edit/Back buttons |
| `Create.cshtml` | `Book` | Form for Title, Author, ISBN, Published Date with client-side validation |
| `Edit.cshtml` | `Book` | Same fields as Create, pre-populated; hidden `BookId` for route binding |
| `Delete.cshtml` | `Book` | Danger-themed confirmation card showing full book details before deletion |

**Search bar behavior (`Index.cshtml`):**
- Submits as GET to `/Books?search=term` — URL is bookmarkable
- A `×` clear button appears only when a search term is active
- Empty state row shown when no results, with context-aware message and action button

### 8.3 Borrow Views

| View | Model | Description |
|---|---|---|
| `Create.cshtml` | `BorrowViewModel` | Form for BorrowerName, BorrowerEmail, Phone; book title shown as read-only banner |
| `Return.cshtml` | `ReturnViewModel` | Confirmation card showing BookTitle, BorrowerName, BorrowDate; hidden `BorrowRecordId` |

### 8.4 Shared Views

| View | Trigger | Description |
|---|---|---|
| `NotFound.cshtml` | Invalid or missing ID | Large search icon, red heading, error message from TempData |
| `Error.cshtml` | Unexpected server exception | Yellow warning icon, error message from TempData |
| `NotAvailable.cshtml` | Borrow attempted on borrowed book | Yellow bookmark-x icon, informs book is unavailable |
| `AlreadyReturned.cshtml` | Return attempted on returned record | Cyan bookmark-check icon, informs book was already returned |

All state pages include a "Back to Book List" button.

---

## 9. Security & Validation

### 9.1 `[BindNever]` — Over-posting Prevention

Prevents model properties from being populated by HTTP request data.

| Property | Why protected |
|---|---|
| `Book.BookId` | Primary key — must never come from a form |
| `Book.IsAvailable` | Controlled exclusively by borrow/return logic |
| `Book.BorrowRecords` | Navigation property, not a form field |
| `BorrowRecord.BorrowDate` | Always set server-side to `DateTime.UtcNow` |
| `BorrowRecord.Book` | Navigation property, not a form field |
| `BorrowViewModel.BookTitle` | Display-only, populated by server from DB |
| `ReturnViewModel.BookTitle/BorrowerName/BorrowDate` | All display-only |

### 9.2 `[ValidateAntiForgeryToken]` — CSRF Protection

Applied to every POST action. ASP.NET Core injects a hidden token into every `<form asp-action="...">` tag and validates it on submission, blocking cross-site request forgery attacks.

### 9.3 Data Annotations

| Annotation | Fields | Purpose |
|---|---|---|
| `[Required]` | Title, Author, ISBN, PublishedDate, BorrowerName, BorrowerEmail, Phone, BookId, BorrowRecordId | Field must not be empty |
| `[StringLength(100)]` | Title, Author, BorrowerName | Input length cap |
| `[RegularExpression]` | ISBN | Enforces `XXX-XXXXXXXXXX` format |
| `[EmailAddress]` | BorrowerEmail | Valid email format |
| `[Phone]` | Phone | Valid phone number format |
| `[DataType(DataType.Date)]` | PublishedDate | Renders as a browser date picker |

### 9.4 Edit Action — Manual Field Mapping

The POST Edit action never binds the whole entity. It fetches the tracked record and copies only safe fields:

```csharp
existingBook.Title = book.Title;
existingBook.Author = book.Author;
existingBook.ISBN = book.ISBN;
existingBook.PublishedDate = book.PublishedDate;
// IsAvailable and BookId are never overwritten
```

---

## 10. Dark Theme & UI

### 10.1 Approach

The UI uses a two-layer dark theme:
- **Bootstrap dark mode** — `<html data-bs-theme="dark">` activates Bootstrap's built-in dark variants for forms, modals, and components
- **Custom CSS** — `wwwroot/css/site.css` defines CSS custom properties (variables) for full control

### 10.2 CSS Custom Properties

```css
:root {
    --bg-primary:    #0f1117;   /* Page background */
    --bg-secondary:  #1a1d27;   /* Navbar, footer, card headers */
    --bg-card:       #1e2130;   /* Card backgrounds */
    --bg-card-hover: #252840;   /* Table row hover */
    --border-color:  #2e3250;   /* All borders */
    --text-primary:  #e2e8f0;   /* Main text */
    --text-muted:    #8892a4;   /* Labels, secondary text */
    --accent-blue:   #4f8ef7;   /* Primary actions, links */
    --accent-green:  #22c55e;   /* Available badge, success */
    --accent-red:    #ef4444;   /* Delete, danger, error */
    --accent-yellow: #f59e0b;   /* Edit, warnings */
    --accent-cyan:   #06b6d4;   /* Info, Already Returned page */
}
```

### 10.3 UI Improvements (Phase 2)

- **Availability badges** — pill-style with colored border + transparent background instead of solid fills
- **ISBN display** — shown in `<code>` with purple color for visual distinction
- **Section titles** — small uppercase micro-labels above headings to indicate the module context
- **Empty state** — search returns a centered icon + message row instead of an empty table
- **State pages** — large icon (5rem), colored heading, descriptive message, back button
- **Table** — `table-hover` with smooth row highlight; responsive wrapper with rounded border
- **Forms** — dark input background (`#12151f`) with blue focus glow
- **Scrollbar** — custom thin dark scrollbar matching the theme

---

## 11. Secret Management

### 11.1 The Problem

Committing database passwords to git exposes credentials to anyone with repository access.

### 11.2 The Solution

| File | Committed | Purpose |
|---|---|---|
| `appsettings.json` | Yes | Safe defaults with `Password=CHANGE_ME` placeholder |
| `appsettings.Development.json` | No (gitignored) | Real password for local development |
| `.env.example` | Yes | Documents what variables contributors need to set |
| `.gitignore` | Yes | Excludes secrets, `bin/`, `obj/` |

### 11.3 How ASP.NET Core Merges Config

At startup, ASP.NET Core reads config files in this order (later values override earlier ones):

```
appsettings.json
    ↓ overridden by
appsettings.Development.json  (when ASPNETCORE_ENVIRONMENT=Development)
    ↓ overridden by
Environment variables
```

`Properties/launchSettings.json` sets `ASPNETCORE_ENVIRONMENT=Development` automatically when running `dotnet run`, so the Development file is always active locally.

### 11.4 Setting Up on a New Machine

1. Copy `.env.example` guidance — create `appsettings.Development.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=LMSystem;User=root;Password=YOUR_PASSWORD;"
  }
}
```
2. This file is gitignored and stays on your machine only.

---

## 12. Setup & Installation Guide

### Prerequisites

| Tool | Version | Install |
|---|---|---|
| .NET SDK | 10.0 | `brew install --cask dotnet-sdk` |
| MySQL | 8.0+ | `brew install mysql` |
| EF Core CLI | Latest | `dotnet tool install --global dotnet-ef` |

### Step-by-step

**1. Install .NET SDK**
```bash
HOMEBREW_NO_AUTO_UPDATE=1 brew install --cask dotnet-sdk
dotnet --version   # should print 10.x.x
```

**2. Install and start MySQL**
```bash
brew install mysql
brew services start mysql
mysql_secure_installation   # set root password when prompted
```

**3. Clone the repo and create your local secrets file**
```bash
git clone https://github.com/YOUR_USERNAME/LMSystem.git
cd LMSystem
```

Create `appsettings.Development.json` (gitignored):
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=LMSystem;User=root;Password=YOUR_PASSWORD;"
  }
}
```

**4. Add EF CLI to PATH**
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

**6. Apply migrations (creates DB + tables + seed data)**
```bash
dotnet ef database update
```

**7. Run the application**
```bash
dotnet run
```

Open `http://localhost:5000` in your browser.

---

## 13. Running the Application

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
| `http://localhost:5000/Books?search=term` | Filtered book listing |
| `http://localhost:5000/Books/Create` | Add new book |
| `http://localhost:5000/Books/Details/{id}` | Book details |
| `http://localhost:5000/Books/Edit/{id}` | Edit book |
| `http://localhost:5000/Books/Delete/{id}` | Delete confirmation |
| `http://localhost:5000/Borrow/Create?bookId={id}` | Borrow a book |
| `http://localhost:5000/Borrow/Return?borrowRecordId={id}` | Return a book |

---

## 14. Key Concepts Explained

### Code First Approach
You write C# model classes first, then EF Core generates SQL to create the matching database tables. No manual SQL required. Changes to models are captured as migrations.

### Dependency Injection
`LibraryContext` is registered in `Program.cs` and injected into controllers via the constructor:
```csharp
public BooksController(LibraryContext context)
{
    _context = context;
}
```
ASP.NET Core's built-in DI container creates one context per HTTP request (scoped lifetime) and disposes it at request end.

### ViewModels vs Domain Models
Domain models (`Book`, `BorrowRecord`) map directly to database tables. ViewModels (`BorrowViewModel`, `ReturnViewModel`) represent what a specific form needs — they may contain a subset of fields, or fields from multiple tables. This prevents over-posting and keeps validation focused on the task.

### Async/Await Pattern
All database calls use async EF Core methods (`ToListAsync`, `FindAsync`, `SaveChangesAsync`). This frees the server thread while waiting for the database, allowing it to handle other requests — critical for performance under concurrent load.

### TempData
One-time messages passed across redirects:
```csharp
TempData["SuccessMessage"] = "Book added successfully.";
return RedirectToAction(nameof(Index));
```
The message is read once in the view and then automatically cleared. Used for success and error feedback after form submissions.

### Navigation Properties
EF Core navigation properties represent relationships:
```csharp
// In Book — one book has many BorrowRecords
public ICollection<BorrowRecord>? BorrowRecords { get; set; }

// In BorrowRecord — each record belongs to one Book
public Book? Book { get; set; }
```
`.Include(b => b.BorrowRecords)` tells EF Core to JOIN the related table in the same query rather than issuing a separate query (lazy loading).

### AsNoTracking
Applied to all read-only queries:
```csharp
_context.Books.AsNoTracking().ToListAsync()
```
EF Core normally tracks every loaded entity to detect changes. `AsNoTracking` skips this for queries where you only need to display data, reducing memory usage and improving speed.

---

## 15. Phase Changelog

### Phase 1
- Initial project setup: ASP.NET Core MVC + EF Core + MySQL (Pomelo)
- `Book` and `BorrowRecord` models with `[BindNever]` and Data Annotations
- `LibraryContext` with seed data for 4 books
- `BooksController`: full CRUD (Index, Details, Create, Edit, Delete)
- Basic `BorrowController` using domain models directly
- Views: Index, Details, Create, Edit, Delete, Borrow/Create, Borrow/Return
- Shared views: NotFound, Error
- Basic CSS overrides

### Phase 2
- **ViewModels**: `BorrowViewModel` and `ReturnViewModel` introduced
- **BorrowController** rewritten to use ViewModels cleanly
- **Edge case views**: `NotAvailable.cshtml`, `AlreadyReturned.cshtml`
- **Dark theme**: Full CSS overhaul with custom properties, Bootstrap dark mode
- **Search bar**: Books Index filters by title, author, ISBN via GET query string
- **Empty state**: Contextual message and action when search returns no results
- **Secret management**: Real password moved to gitignored `appsettings.Development.json`
- **launchSettings.json**: Ensures `ASPNETCORE_ENVIRONMENT=Development` on `dotnet run`
- **`.gitignore`**: Excludes `bin/`, `obj/`, secrets, OS files
- **`.env.example`**: Template for contributors

---

*Documentation updated for LMSystem Phase 1 & 2 — July 2026*
