using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using OnlineQuizApp.Helpers;
using OnlineQuizApp.Models;
using OnlineQuizApp.Models.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Cookie authentication (custom auth, no Identity)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Apply migrations & seed data on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        db.Database.Migrate(); // apply migrations
        SeedData.EnsureSeedData(db); // seed admin
    }
    catch (Exception ex)
    {
        Console.WriteLine("Error while migrating or seeding DB: " + ex.Message);
    }
}

// Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();


// Seed helper class (put in new file under Data/SeedData.cs ideally)
public static class SeedData
{
    public static void EnsureSeedData(AppDbContext db)
    {
        if (!db.Users.Any(u => u.Email == "admin@onlinequiz.local"))
        {
            PasswordHelper.CreatePasswordHash("Admin@123", out var hash, out var salt);
            db.Users.Add(new User
            {
                Name = "Admin",
                Email = "admin@onlinequiz.local",
                PasswordHash = hash,
                PasswordSalt = salt,
                Role = "Admin"
            });
            db.SaveChanges();
            Console.WriteLine("Seeded admin@onlinequiz.local / Admin@123");
        }
    }
}
