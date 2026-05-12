using Microsoft.AspNetCore.Identity;

namespace movieapp;

// IdentityUser already has:
// Email, PasswordHash, UserName, Id
// We can add our own fields below
public class AppUser : IdentityUser
{
    public string FullName { get; set; } = "";
}