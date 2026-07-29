using LMSystem.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Register EF Core DbContext dynamically (supports SQLite and MySQL)
var provider = builder.Configuration.GetValue<string>("DatabaseProvider") ?? "SQLite";

if (provider.Equals("MySQL", StringComparison.OrdinalIgnoreCase))
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    builder.Services.AddDbContext<LibraryContext>(options =>
        options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
}
else
{
    var connectionString = builder.Configuration.GetConnectionString("SqliteConnection") ?? "Data Source=LMSystem.db";
    builder.Services.AddDbContext<LibraryContext>(options =>
        options.UseSqlite(connectionString));
}

var app = builder.Build();

// Ensure database is up to date on startup
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<LibraryContext>();
    var conn = dbContext.Database.GetDbConnection();
    await conn.OpenAsync();

    // Ensure __EFMigrationsHistory table exists
    using (var cmd = conn.CreateCommand())
    {
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS ""__EFMigrationsHistory"" (
                ""MigrationId"" TEXT NOT NULL CONSTRAINT ""PK___EFMigrationsHistory"" PRIMARY KEY,
                ""ProductVersion"" TEXT NOT NULL
            );";
        await cmd.ExecuteNonQueryAsync();
    }

    // Mark existing migrations as applied if tables already exist
    // (handles case where DB was created via EnsureCreated without migration history)
    using (var cmd = conn.CreateCommand())
    {
        cmd.CommandText = @"
            INSERT OR IGNORE INTO ""__EFMigrationsHistory"" (""MigrationId"", ""ProductVersion"")
            VALUES
                ('20260721131032_InitialCreate', '10.0.10'),
                ('20260722183721_Phase3_StudentsLibrarians', '10.0.10');";
        await cmd.ExecuteNonQueryAsync();
    }

    // Now apply any pending migrations (e.g. AddPublications)
    await dbContext.Database.MigrateAsync();

    await conn.CloseAsync();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Default route — starts at Login page
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");

app.Run();
