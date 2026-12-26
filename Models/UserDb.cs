using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace MovieTicketWeb.Models
{

    //one email one account
    [Index(nameof(Email), IsUnique = true)]
    public class UserDb
    {
        [Key]
        public int UserId { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Email { get; set; } = "";

        public string PasswordHash { get; set; } = "";

        public DateTime SignUpDate { get; set; } = DateTime.Now;

        public string Role { get; set; } = "Customer"; // Default role is "Customer"
    }
}