using System.ComponentModel.DataAnnotations;

namespace FitnessZal.Models.ViewModels
{
    public class MurabbiyEditVM
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Ism { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Familiya { get; set; }

        [StringLength(100)]
        [Display(Name = "Yo'nalish")]
        public string? Yonalish { get; set; } // ← Yunalish → Yonalish o'zgartirildi

        [Range(0, 50)]
        public int Tajriba { get; set; }

        [Phone]
        public string? Telefon { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [StringLength(1000)]
        public string? Biografiya { get; set; }

        [Display(Name = "Joriy rasm")]
        public string? JoriyRasm { get; set; } // ← MavjudRasm → JoriyRasm o'zgartirildi

        [Display(Name = "Yangi rasm")]
        public IFormFile? RasmFile { get; set; }

        public bool Faol { get; set; }
    }
}