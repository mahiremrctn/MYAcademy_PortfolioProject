using System.ComponentModel.DataAnnotations;
namespace MYAcademy_PortfolioProject.Entities
{
    public class HeroSection
    {
        public int HeroSectionId { get; set; }
        [Required(ErrorMessage = "Selamlama boş bırakılamaz.")]
        [StringLength(100, ErrorMessage = "Selamlama en fazla 100 karakter olabilir.")]
        public string Greeting { get; set; }
        [Required(ErrorMessage = "Başlık boş bırakılamaz.")]
        [StringLength(200, ErrorMessage = "Başlık en fazla 200 karakter olabilir.")]
        public string Title { get; set; }
        [Required(ErrorMessage = "Açıklama boş bırakılamaz.")]
        [StringLength(1000, ErrorMessage = "Açıklama en fazla 1000 karakter olabilir.")]
        public string Description { get; set; }
        [StringLength(300)]
        public string? MainImageUrl { get; set; }

    }
}
