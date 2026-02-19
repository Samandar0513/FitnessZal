using System.ComponentModel.DataAnnotations;

namespace FitnessZal.Models.ViewModels
{
    public class MashgulotCreateVM
    {
        [Required(ErrorMessage = "Mashg'ulot nomi kiritilishi shart")]
        [StringLength(100)]
        public string Nomi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sana kiritilishi shart")]
        public DateTime Sana { get; set; } = DateTime.Now;

        [Required]
        public TimeSpan BoshlanishVaqti { get; set; } = new TimeSpan(9, 0, 0);

        [Required]
        public TimeSpan TugashVaqti { get; set; } = new TimeSpan(10, 0, 0);

        [StringLength(500)]
        public string? Tavsif { get; set; }

        [Range(1, 100)]
        public int MaksimalIshtirokchilar { get; set; } = 20;

        [Required]
        public int MurabbiyId { get; set; }
        [Required(ErrorMessage = "Hafta kuni kiritilishi shart")]
        [StringLength(20)]
        public string HaftaKuni { get; set; } = string.Empty;
    }
}
