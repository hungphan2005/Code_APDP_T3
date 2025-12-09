using System.ComponentModel.DataAnnotations;

namespace SSMSAPDP.ViewModels
{
    public class LoginVM
    {
        [Required(ErrorMessage = "Please enter your username")]
        public string? Username { get; set; }

        [Required(ErrorMessage = "Please enter password")]
        [DataType(DataType.Password)]
        public string? Password { get; set; }
    }
}