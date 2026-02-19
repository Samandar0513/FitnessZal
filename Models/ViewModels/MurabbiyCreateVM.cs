using System.ComponentModel.DataAnnotations;

namespace FitnessZal.Models.ViewModels
{
    public class MurabbiyCreateVM
    {
        [Required]
        [StringLength(100)]
        public string Ism { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Familiya { get; set; }

        [StringLength(100)]
        public string? Yunalish { get; set; } // ← TO'G'RI! (Yonalish EMAS)

        [Range(0, 50)]
        public int Tajriba { get; set; }

        [Phone]
        public string? Telefon { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [StringLength(1000)]
        public string? Biografiya { get; set; }

        public IFormFile? RasmFile { get; set; }
    }
}
