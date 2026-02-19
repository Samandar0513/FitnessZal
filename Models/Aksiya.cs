using System.ComponentModel.DataAnnotations;

namespace FitnessZal.Models
{
    public class Aksiya
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Nomi { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Tavsif { get; set; }

        [Range(0, 100)]
        public int FoizChegirma { get; set; } = 0; // ← TO'G'RI NOM!

        public string? Rasm { get; set; }

        [Required]
        public DateTime BoshlanishSana { get; set; }

        [Required]
        public DateTime TugashSana { get; set; }

        public bool Faol { get; set; } = true;
        public DateTime YaratilganVaqt { get; set; } = DateTime.Now;
    }
}