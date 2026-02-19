using System.ComponentModel.DataAnnotations;

namespace FitnessZal.Models.ViewModels
{
    public class XizmatCreateVM
    {
        [Required(ErrorMessage = "Xizmat nomi kiritilishi shart")]
        [StringLength(100)]
        public string Nomi { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Tavsif { get; set; }

        [Required(ErrorMessage = "Narx kiritilishi shart")]
        [Range(0, double.MaxValue)]
        public decimal Narx { get; set; }

        public IFormFile? RasmFile { get; set; }
    }
}
