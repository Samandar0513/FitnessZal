using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessZal.Models
{
    public class Mashgulotlar
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nomi { get; set; } = string.Empty;

        [Required]
        public DateTime Sana { get; set; }

        [Required]
        public TimeSpan BoshlanishVaqti { get; set; }

        [Required]
        public TimeSpan TugashVaqti { get; set; }

        [StringLength(500)]
        public string? Tavsif { get; set; }

        [Range(1, 100)]
        public int MaksimalIshtirokchilar { get; set; } = 20;

        public int HozirgiIshtirokchilar { get; set; } = 0;

        [Required]
        public int MurabbiyId { get; set; }

        [ForeignKey("MurabbiyId")]
        public Murabbiylar? Murabbiy { get; set; }

        public bool Faol { get; set; } = true;
        public DateTime YaratilganVaqt { get; set; } = DateTime.Now;
        [StringLength(20)]
        public string HaftaKuni { get; set; } = string.Empty;
    }
}