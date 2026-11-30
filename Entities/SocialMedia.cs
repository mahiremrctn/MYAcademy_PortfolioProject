using System.ComponentModel.DataAnnotations;

namespace MYAcademy_PortfolioProject.Entities
{
    public class SocialMedia
    {
        public int SocialMediaId { get; set; }

        [Required(ErrorMessage = "Platform adı boş bırakılamaz.")]
        [StringLength(50, ErrorMessage = "Platform adı en fazla 50 karakter olabilir.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Adres boş bırakılamaz.")]
        [Url(ErrorMessage = "Geçerli bir adres giriniz (https:// ile başlamalı).")]
        [StringLength(300, ErrorMessage = "Adres en fazla 300 karakter olabilir.")]
        public string Url { get; set; }

        [Required(ErrorMessage = "İkon sınıfı boş bırakılamaz.")]
        [StringLength(50, ErrorMessage = "İkon sınıfı en fazla 50 karakter olabilir.")]
        public string IconClass { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
