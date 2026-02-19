using System.ComponentModel.DataAnnotations;

namespace FitnessZal.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email kiritilishi shart")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Parol kiritilishi shart")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }
}
