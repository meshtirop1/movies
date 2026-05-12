using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using movieapp;
using movieapp.Components;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();

// Database — same as before
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=movies.db"));

// Identity — this registers:
// - UserManager (create/find users)
// - SignInManager (login/logout)
// - RoleManager (roles)
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
    {
        // Password rules — like Django's password validators
        options.Password.RequireDigit = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredLength = 6;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// Tells the app where to redirect if not logged in
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/login";
});

// This allows Blazor to read the auth state

var app = builder.Build();

// Auto-create ALL tables including Identity tables
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    // Seed movies if none exist
    DataSeeder.Seed(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

// Authentication must come before Authorization
app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
// Auth endpoints
app.MapPost("/auth/register", async (
    UserManager<AppUser> userManager,
    [Microsoft.AspNetCore.Mvc.FromForm] string fullName,
    [Microsoft.AspNetCore.Mvc.FromForm] string email,
    [Microsoft.AspNetCore.Mvc.FromForm] string password) =>
{
    var user = new AppUser { FullName = fullName, Email = email, UserName = email };
    var result = await userManager.CreateAsync(user, password);
    return result.Succeeded ? Results.Redirect("/login?registered=true") : Results.Redirect("/register?error=true");
});

app.MapPost("/auth/login", async (
    SignInManager<AppUser> signInManager,
    [Microsoft.AspNetCore.Mvc.FromForm] string email,
    [Microsoft.AspNetCore.Mvc.FromForm] string password) =>
{
    var result = await signInManager.PasswordSignInAsync(email, password, true, false);
    return result.Succeeded ? Results.Redirect("/") : Results.Redirect("/login?error=true");
});

app.MapPost("/auth/logout", async (SignInManager<AppUser> signInManager) =>
{
    await signInManager.SignOutAsync();
    return Results.Redirect("/login");
});

app.Run();