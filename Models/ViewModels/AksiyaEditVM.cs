using System.ComponentModel.DataAnnotations;

namespace FitnessZal.Models.ViewModels
{
    public class AksiyaEditVM
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Nomi { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Tavsif { get; set; }

        [Range(0, 100)]
        public int FoizChegirma { get; set; } // ← TO'G'RI!

        [Required]
        public DateTime BoshlanishSana { get; set; }

        [Required]
        public DateTime TugashSana { get; set; }

        public string? MavjudRasm { get; set; } // ← TO'G'RI! (JoriyRasm EMAS)
        public IFormFile? RasmFile { get; set; }
        public bool Faol { get; set; }
    }
}
