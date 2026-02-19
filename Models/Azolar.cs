using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessZal.Models
{
    public class Azolar
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ism kiritilishi shart")]
        [StringLength(100)]
        public string Ism { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Familiya { get; set; }

        [Required(ErrorMessage = "Telefon raqam kiritilishi shart")]
        [Phone]
        public string Telefon { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }

        public DateTime TugilganSana { get; set; }

        [StringLength(10)]
        public string? Jins { get; set; } // Erkak/Ayol

        [StringLength(500)]
        public string? Manzil { get; set; }

        public string? Rasm { get; set; }

        // A'zolik ma'lumotlari
        public DateTime AzolikBoshlanganSana { get; set; } = DateTime.Now;
        public DateTime? AzolikTugashSana { get; set; }

        public bool FaolAzolik { get; set; } = true;

        [Required]
        public int TarifId { get; set; }

        [ForeignKey("TarifId")]
        public Tariflar? Tarif { get; set; }

        public DateTime YaratilganVaqt { get; set; } = DateTime.Now;

        // Navigation properties
        public ICollection<AzolikTarixi>? AzolikTarixi { get; set; }
    }
}