using System.ComponentModel.DataAnnotations;

namespace MYAcademy_PortfolioProject.Entities
{
    public class About
    {
        public int AboutId { get; set; }

        [Required(ErrorMessage = "Ad soyad boş bırakılamaz.")]
        [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir.")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Unvan boş bırakılamaz.")]
        [StringLength(100, ErrorMessage = "Unvan en fazla 100 karakter olabilir.")]
        public string JobTitle { get; set; }

        [Required(ErrorMessage = "Başlık boş bırakılamaz.")]
        [StringLength(200, ErrorMessage = "Başlık en fazla 200 karakter olabilir.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Tanıtım yazısı boş bırakılamaz.")]
        [StringLength(2000, ErrorMessage = "Tanıtım yazısı en fazla 2000 karakter olabilir.")]
        public string Description { get; set; }

        [StringLength(300)]
        public string? ImageUrl { get; set; }

        [Range(0, 60, ErrorMessage = "Deneyim yılı 0 ile 60 arasında olmalıdır.")]
        public int ExperienceYears { get; set; }
    }
}
