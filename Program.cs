// ============================================
// Program.cs - FitnessZal - TO'LIQ TO'G'RILANGAN
// ============================================
using FitnessZal.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ============================================
// 1. SERVICES CONFIGURATION
// ============================================

// Database configuration
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(30),
            errorNumbersToAdd: null
        )
    )
);

// Identity configuration
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    // Password settings
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 4;
    options.Password.RequiredUniqueChars = 0;

    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // User settings
    options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// Configure cookie settings
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromDays(30);
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.SlidingExpiration = true;
});

// Add MVC
builder.Services.AddControllersWithViews();

// ========== QO'SHILDI: Session ==========
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ============================================
// 2. BUILD APP
// ============================================
var app = builder.Build();

// ============================================
// 3. SEED ADMIN USER AND INITIAL DATA
// ============================================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();

    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        // Ensure database is created
        logger.LogInformation("Database migration boshlandi...");
        await context.Database.MigrateAsync();
        logger.LogInformation("Database migration muvaffaqiyatli yakunlandi!");

        // Create Admin role if it doesn't exist
        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            logger.LogInformation("Admin role yaratilmoqda...");
            await roleManager.CreateAsync(new IdentityRole("Admin"));
            logger.LogInformation("Admin role yaratildi!");
        }

        // Create User role
        if (!await roleManager.RoleExistsAsync("User"))
        {
            await roleManager.CreateAsync(new IdentityRole("User"));
        }

        // Create admin user
        var adminEmail = "admin@fitness.uz";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser == null)
        {
            logger.LogInformation("Admin user yaratilmoqda...");
            adminUser = new IdentityUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(adminUser, "Admin123");

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
                logger.LogInformation("Admin user muvaffaqiyatli yaratildi!");
                logger.LogInformation("Email: {Email}, Parol: Admin123", adminEmail);
            }
            else
            {
                logger.LogError("Admin user yaratishda xatolik: {Errors}",
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }
        else
        {
            // Agar user bor bo'lsa, lekin Admin role yo'q bo'lsa - qo'shish
            var roles = await userManager.GetRolesAsync(adminUser);
            if (!roles.Contains("Admin"))
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
                logger.LogInformation("Mavjud userga Admin role qo'shildi");
            }
        }

        logger.LogInformation("Barcha sozlamalar tayyor!");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Dastur sozlash jarayonida xatolik yuz berdi!");
        throw;
    }
}

// ============================================
// 4. MIDDLEWARE PIPELINE
// ============================================

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// ========== QO'SHILDI: Session middleware ==========
app.UseSession();

// Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

// ============================================
// 5. ROUTING - TO'LIQ QAYTA TUZATILDI
// ============================================

// ========== QO'SHILDI: Admin area uchun maxsus route ==========
app.MapAreaControllerRoute(
    name: "Admin",
    areaName: "Admin",
    pattern: "Admin/{controller=Dashboard}/{action=Index}/{id?}");

// ========== QO'SHILDI: Account controller uchun ==========
app.MapControllerRoute(
    name: "account",
    pattern: "Account/{action=Login}/{id?}",
    defaults: new { controller = "Account" });

// ========== QO'SHILDI: Barcha area lar uchun umumiy route ==========
app.MapControllerRoute(
    name: "areaRoute",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

// ========== QO'SHILDI: Asosiy route ==========
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ========== QO'SHILDI: Fallback route ==========
app.MapFallbackToController("Index", "Home");

// ============================================
// 6. RUN APPLICATION
// ============================================
app.Logger.LogInformation("Dastur ishga tushdi!");
app.Logger.LogInformation("Admin panel: https://localhost:{Port}/Admin/Dashboard",
    app.Urls.FirstOrDefault()?.Replace("https://localhost:", ""));
app.Logger.LogInformation("Admin: admin@fitness.uz / Admin123");

app.Run();