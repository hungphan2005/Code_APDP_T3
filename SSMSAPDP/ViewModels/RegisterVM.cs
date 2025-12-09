using System.ComponentModel.DataAnnotations;

namespace SSMSAPDP.ViewModels
{
    public class RegisterVM
    {
        [Required(ErrorMessage = "Please enter your username")]
        public string? Username { get; set; }

        [Required(ErrorMessage = "Please enter password")]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [Required(ErrorMessage = "Please confirm password")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string? ConfirmPassword { get; set; }

        [Required(ErrorMessage = "Enter your full name")]
        public string? FullName { get; set; }

        [Required(ErrorMessage = "Enter Email")]
        [EmailAddress(ErrorMessage = "Invalid email")]
        public string? Email { get; set; }

        public string? Phone { get; set; } 

        [Required(ErrorMessage = "Choose a role")]
        public string? Role { get; set; }
    }
}