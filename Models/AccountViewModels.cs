using System.ComponentModel.DataAnnotations;

namespace MovieTicketWeb.Models;

public class LoginViewModel
{
    [Display (Name = "Email")]
    [Required (ErrorMessage = "Email is required")]
    [EmailAddress (ErrorMessage = "Invalid email address")]

    public string Email { get; set; } = "";

    [Display (Name = "Password")]
    [Required (ErrorMessage = "Password is required")]
    [DataType (DataType.Password)]
    public string Password { get; set; } = "";
}

//HW 6 signupviewmodel
// HW6: what the Sign-up form sends back to the server.
public class SignUpViewModel
{
    [Display(Name = "First name")]
    [Required  (ErrorMessage = "First Name is required")]
    [StringLength(50)]
    public string FirstName { get; set; } = "";

    [Display(Name = "Last name")]
    [Required (ErrorMessage = "Last Name is required")]
    [StringLength(50)]
    public string LastName { get; set; } = "";

    [Display(Name = "Email")]
    [Required (ErrorMessage = "Email is required")]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = "";

    [Display(Name = "Password")]
    [Required (ErrorMessage = "Password is required")]
    [StringLength(100, MinimumLength = 8)]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Display(Name = "Confirm password")]
    [Required (ErrorMessage = "Confirm Password is required")]
    [Compare(nameof(Password))]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = "";
}
