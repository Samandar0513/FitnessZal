using System.ComponentModel.DataAnnotations;

namespace FitnessZal.Models
{
    public class Xizmatlar
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nomi { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Tavsif { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal Narx { get; set; } // ← TO'G'RI NOM! (Narxi EMAS)

        public string? Rasm { get; set; }

        public bool Faol { get; set; } = true;
        public DateTime YaratilganVaqt { get; set; } = DateTime.Now;
    }
}