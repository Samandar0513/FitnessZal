using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessZal.Models
{
    public class AzolikTarixi
    {
        public int Id { get; set; }

        [Required]
        public int AzoId { get; set; }

        [ForeignKey("AzoId")]
        public Azolar? Azo { get; set; }

        [Required]
        public int TarifId { get; set; }

        [ForeignKey("TarifId")]
        public Tariflar? Tarif { get; set; }

        [Required]
        public decimal TolanganSumma { get; set; }

        public DateTime TolovSanasi { get; set; } = DateTime.Now;

        public DateTime BoshlanishSana { get; set; }
        public DateTime TugashSana { get; set; }

        [StringLength(20)]
        public string TolovTuri { get; set; } = "Naqd"; // Naqd, Karta, Transfer

        [StringLength(500)]
        public string? Izoh { get; set; }

        public DateTime YaratilganVaqt { get; set; } = DateTime.Now;
    }
}