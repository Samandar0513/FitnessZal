using System.ComponentModel.DataAnnotations;

namespace FitnessZal.Models.ViewModels
{
    public class AzoCreateVM
    {
        [Required(ErrorMessage = "Ism kiritilishi shart")]
        [StringLength(100)]
        public string Ism { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Familiya { get; set; }

        [Required(ErrorMessage = "Telefon raqam kiritilishi shart")]
        [Phone]
        public string Telefon { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        public DateTime TugilganSana { get; set; }

        [Required]
        public string Jins { get; set; } = string.Empty;

        public string? Manzil { get; set; }

        [Required]
        public int TarifId { get; set; }

        public IFormFile? RasmFile { get; set; }
    }
}
