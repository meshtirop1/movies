using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace movieapp;

// Changed from DbContext to IdentityDbContext<AppUser>
// This is like adding django.contrib.auth to INSTALLED_APPS
public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Our Movies table stays exactly the same
    public DbSet<Movie> Movies { get; set; }
}