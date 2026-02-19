using System.ComponentModel.DataAnnotations;

namespace FitnessZal.Models
{
    public class Murabbiylar
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Ism { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Familiya { get; set; }

        [StringLength(100)]
        public string? Yunalish { get; set; } // ← TO'G'RI NOM! (Yonalish EMAS)

        [Range(0, 50)]
        public int Tajriba { get; set; }

        [Phone]
        public string? Telefon { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        public string? Rasm { get; set; }

        [StringLength(1000)]
        public string? Biografiya { get; set; }

        public bool Faol { get; set; } = true;
        public DateTime YaratilganVaqt { get; set; } = DateTime.Now;

        public ICollection<Mashgulotlar>? Mashgulotlar { get; set; }
    }
}