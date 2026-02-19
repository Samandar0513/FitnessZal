using System.ComponentModel.DataAnnotations;

namespace FitnessZal.Models
{
    public class Tariflar
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tarif nomi kiritilishi shart")]
        [StringLength(100)]
        public string Nomi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Narx kiritilishi shart")]
        [Range(0, double.MaxValue, ErrorMessage = "Narx musbat bo'lishi kerak")]
        public decimal Narx { get; set; }

        [Required(ErrorMessage = "Muddat kiritilishi shart")]
        [Range(1, 365, ErrorMessage = "Muddat 1 dan 365 kungacha")]
        public int Muddat { get; set; } // kunlarda

        [StringLength(1000)]
        public string? Tavsif { get; set; }

        // Nimalar kiradi (virgul bilan ajratilgan)
        public string? Qamrovi { get; set; }

        public bool Faol { get; set; } = true;
        public DateTime YaratilganVaqt { get; set; } = DateTime.Now;

        // Navigation property
        public ICollection<Azolar>? Azolar { get; set; }
    }
}