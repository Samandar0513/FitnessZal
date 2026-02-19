using System.ComponentModel.DataAnnotations;

namespace FitnessZal.Models.ViewModels
{
    public class XizmatEditVM
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nomi { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Tavsif { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal Narx { get; set; }

        public string? MavjudRasm { get; set; }
        public IFormFile? RasmFile { get; set; }
        public bool Faol { get; set; }
    }
}
