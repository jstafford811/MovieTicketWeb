using System.ComponentModel.DataAnnotations; // the validation attributes live here
using Microsoft.AspNetCore.Mvc.ModelBinding; // [BindNever] lives here

namespace MovieTicketWeb.Models; // folder path

public class PaymentViewModel
{
    // ---------- Part 1: the order (hidden fields) ----------
    public List<int> MovieId { get; set; } = new List<int>();

    public List<string> Format { get; set; } = new List<string>();

    public List<int> Quantity { get; set; } = new List<int>();

    // Week 12a: the fourth list, one showtime per order line
    public List<int> TimeSlotId { get; set; } = new List<int>();

    // [BindNever]: do not bind Orders from the browser; the controller constructs these rows.
    [BindNever]
    public List<TicketOrder> Orders { get; set; } = new List<TicketOrder>();

    // ---------- Part 2: what the customer types ----------
    [Display(Name = "Full name")]
    [Required(ErrorMessage = "Enter your full name.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be 2 to 50 characters.")]
    public string FullName { get; set; } = "";

    [Display(Name = "Email")]
    [Required(ErrorMessage = "Enter your email address.")]
    [EmailAddress(ErrorMessage = "Enter a valid email, like wildcat@ksu.edu.")]
    public string Email { get; set; } = "";

    [Display(Name = "Card number")]
    [Required(ErrorMessage = "Enter your card number.")]
    [RegularExpression(@"^\d{16}$", ErrorMessage = "Card number must be exactly 16 digits, no spaces.")]
    public string CardNumber { get; set; } = "";

    [Display(Name = "Exp. month")]
    [Range(1, 12, ErrorMessage = "Choose the expiration month.")]
    public int ExpMonth { get; set; }

    [Display(Name = "Exp. year")]
    [Range(2026, 2035, ErrorMessage = "Choose the expiration year.")]
    public int ExpYear { get; set; }

    [Display(Name = "CVV")]
    [Required(ErrorMessage = "Enter the 3-digit CVV.")]
    [RegularExpression(@"^\d{3}$", ErrorMessage = "CVV must be exactly 3 digits.")]
    public string Cvv { get; set; } = "";

    [Display(Name = "Billing ZIP code")]
    [Required(ErrorMessage = "Enter your billing ZIP code.")]
    [RegularExpression(@"^\d{5}$", ErrorMessage = "ZIP code must be exactly 5 digits.")]
    public string ZipCode { get; set; } = "";
}
