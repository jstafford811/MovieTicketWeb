using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using MovieTicketWeb.Models;
namespace MovieTicketWeb.Data;
public static class AdminSetup
{
 public static void Run(MovieTicketDbContext db, IConfiguration configuration)
 {
 if (db.UserDbs.Any(user => user.Role == "Admin"))
 {
 Console.WriteLine("An Admin already exists. The database was unchanged.");
 return;
 }
 string email = (configuration["AdminSetup:Email"] ??
"").Trim().ToLowerInvariant();
 string password = configuration["AdminSetup:Password"] ?? "";
 if (string.IsNullOrWhiteSpace(email) ||!new
EmailAddressAttribute().IsValid(email) || password.Length < 8 || // HW6: same 8-character minimum as SignUp
 string.IsNullOrWhiteSpace(password))
 {
 throw new InvalidOperationException(
 "using dotnet user-secrets in VS Code before starting the app.");
 }
 
if (db.UserDbs.Any(user => user.Email == email))
 {
 throw new InvalidOperationException(
 "That email belongs to an existing account. Choose a different Admin email.");
 }
 var admin = new UserDb
 {
 FirstName = "Theater",
 LastName = "Manager",
 Email = email,
 Role = "Admin",
 SignUpDate = DateTime.UtcNow
 };
 admin.PasswordHash = new PasswordHasher<UserDb>().HashPassword(admin,
password);
 db.UserDbs.Add(admin);
 db.SaveChanges();
 Console.WriteLine("The Admin account was created.");
 }
}