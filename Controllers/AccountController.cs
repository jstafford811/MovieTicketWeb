using System.Security.Claims; // Claims for remembering user identity
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;  // Cookie - login
using Microsoft.AspNetCore.Identity; // Hashing or verifieing passwords
using Microsoft.AspNetCore.Mvc;
using MovieTicketWeb.Data;
using MovieTicketWeb.Models;

namespace MovieTicketWeb.Controllers;
public class AccountController : Controller
{
 private readonly MovieTicketDbContext _db;
 // Checks typed passwords against a stored hash; never stores plain passwords.
//giving controller access to the DB
 private readonly PasswordHasher<UserDb> _hasher = new
PasswordHasher<UserDb>();
 public AccountController(MovieTicketDbContext db)
 {
 _db = db;
 }

 [HttpGet]
//returnURL:
public IActionResult Login(string? returnUrl = null)
  {
 ViewData["ReturnUrl"] = returnUrl;
 return View(new LoginViewModel());
  } 

[HttpPost]
[ValidateAntiForgeryToken]
//IactionResult : Synchronous methods
// async Task<> -- IactionResult  , but it will (await)

public async Task<IActionResult> Login(LoginViewModel login, string? returnUrl =
null)
{
    ViewData["ReturnUrl"] = returnUrl;
 // chech email format
if (!ModelState.IsValid)
 {
    return View(login);
 }
     string email = login.Email.Trim().ToLowerInvariant();
 // find the account by email
    UserDb? user = _db.UserDbs.FirstOrDefault(u => u.Email == email);
 // reject if the account doesnt exsist or the password it has doesnt match
 if (user == null ||
 _hasher.VerifyHashedPassword(user, user.PasswordHash, login.Password) ==
PasswordVerificationResult.Failed)
 {
 // The empty key "" sends a general error to the ModelOnly summary.
    ModelState.AddModelError("", "Email or password is incorrect.");
    return View(login);
 }
 // Finish creating the login cookie before sending the browser to another
    await SignInUser(user);
    if (Url.IsLocalUrl(returnUrl))
 {
    return LocalRedirect(returnUrl);
 }
 // if no value returnurl, open the home page.
 return RedirectToAction("Index", "Home");
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Logout()
{
 // Remove the login cookie so the browser is signed out.
 await
HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
 return RedirectToAction("Index", "Home");
}
// HW6 Door 1: [GET] /Account/SignUp shows the empty sign-up form.
[HttpGet]
public IActionResult SignUp()
{
 // return the view with a new SignUpViewModel (opens Views/Account/SignUp.cshtml)
 return View(new SignUpViewModel());
}

// HW6 Door 2: [POST] check the form, save the new account, sign it in.
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> SignUp(SignUpViewModel signUp)
{
 // 1. return the form if the attributes failed
 if (!ModelState.IsValid)
 {
    return View(signUp);
 }
 // 2. normalize the email the same way as Login, then check for a duplicate
    string email = signUp.Email.Trim().ToLowerInvariant();
 if (_db.UserDbs.Any(u => u.Email == email))
 {
 // the key "Email" puts the error under the Email box
    ModelState.AddModelError("Email", "An account with this email already exists. Log in instead.");
    return View(signUp);
 }
 // 3. create the UserDb; the server sets the role, never the form
    UserDb user = new UserDb();
    user.FirstName = signUp.FirstName.Trim();
    user.LastName = signUp.LastName.Trim();
    user.Email = email;
    user.SignUpDate = DateTime.UtcNow;
    user.Role = "Customer";
    user.PasswordHash = _hasher.HashPassword(user, signUp.Password);
 // 4. add the row and save; SaveChanges fills in user.UserId
    _db.UserDbs.Add(user);
    _db.SaveChanges();
 // 5. write the cookie
    await SignInUser(user);
 // 6. go to the Movies page
 return RedirectToAction("Index", "Home");
}
[HttpGet]
public IActionResult AccessDenied()
{
 return View();
}


// Shared helper for Login (and HW6 SignUp); creates the user login cookie.
private async Task SignInUser(UserDb user)
{
 List<Claim> claims = new List<Claim>
 {
 // UserId identifies the exact row in UserDbs.
 new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
 // Email becomes User.Identity.Name.
 new Claim(ClaimTypes.Name, user.Email),
 // First name is an optional personal detail.
 new Claim(ClaimTypes.GivenName, user.FirstName),
 // Role is used for Admin-only access in Week 13b.
 new Claim(ClaimTypes.Role, user.Role)
 };
 ClaimsIdentity identity = new ClaimsIdentity(claims,
CookieAuthenticationDefaults.AuthenticationScheme);
 ClaimsPrincipal principal = new ClaimsPrincipal(identity);
 // Store these claims in a protected authentication cookie.
 await
HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
principal);
} 

}


