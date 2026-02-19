using System.ComponentModel.DataAnnotations;

namespace FitnessZal.Models.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Email kiritilishi shart")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Parol kiritilishi shart")]
        [StringLength(100, MinimumLength = 4, ErrorMessage = "Parol kamida 4 ta belgidan iborat bo'lishi kerak")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Parollar mos kelmadi")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
