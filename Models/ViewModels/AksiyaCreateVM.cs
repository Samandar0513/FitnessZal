using System.ComponentModel.DataAnnotations;

namespace FitnessZal.Models.ViewModels
{
    public class AksiyaCreateVM
    {
        [Required]
        [StringLength(200)]
        public string Nomi { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Tavsif { get; set; }

        [Range(0, 100)]
        public int FoizChegirma { get; set; } // ← TO'G'RI!

        [Required]
        public DateTime BoshlanishSana { get; set; } = DateTime.Now;

        [Required]
        public DateTime TugashSana { get; set; } = DateTime.Now.AddDays(30);

        public IFormFile? RasmFile { get; set; }
    }
}
