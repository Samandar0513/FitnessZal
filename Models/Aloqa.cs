using System.ComponentModel.DataAnnotations;

namespace FitnessZal.Models
{
    public class Aloqa
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ism kiritilishi shart")]
        [StringLength(100)]
        public string Ism { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email kiritilishi shart")]
        [EmailAddress(ErrorMessage = "Noto'g'ri email formati")]
        public string Email { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "Telefon raqam 20 belgidan oshmasin")]
        public string? Telefon { get; set; }

        [Required(ErrorMessage = "Mavzu kiritilishi shart")]
        [StringLength(200, ErrorMessage = "Mavzu 200 belgidan oshmasin")]
        public string Mavzu { get; set; } = string.Empty;

        [Required(ErrorMessage = "Xabar kiritilishi shart")]
        [StringLength(2000, ErrorMessage = "Xabar 2000 belgidan oshmasin")]
        public string Xabar { get; set; } = string.Empty;

        public bool Oqilgan { get; set; } = false;
        public DateTime YuborilganSana { get; set; } = DateTime.Now;
    }
}