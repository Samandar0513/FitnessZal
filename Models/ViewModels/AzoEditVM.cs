using System.ComponentModel.DataAnnotations;

namespace FitnessZal.Models.ViewModels
{
    public class AzoEditVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ism kiritish majburiy")]
        [StringLength(100)]
        public string Ism { get; set; }

        [Required(ErrorMessage = "Familiya kiritish majburiy")]
        [StringLength(100)]
        public string Familiya { get; set; }

        [Required(ErrorMessage = "Telefon raqam kiritish majburiy")]
        [Phone]
        public string Telefon { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        public DateTime TugilganSana { get; set; }

        public string? Manzil { get; set; }

        public IFormFile? RasmFile { get; set; }

        public string? JoriyRasm { get; set; }

        public int? TarifId { get; set; }

        public bool Faol { get; set; }
    }
}
