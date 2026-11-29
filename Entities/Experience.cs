using System.ComponentModel.DataAnnotations;

namespace MYAcademy_PortfolioProject.Entities
{
    public class Experience
    {
        public int ExperienceId { get; set; }
        [Required(ErrorMessage = "Pozisyon adı boş bırakılamaz.")]
        [StringLength(100, ErrorMessage = "Pozisyon adı en fazla 100 karakter olabilir.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Şirket adı boş bırakılamaz.")]
        [StringLength(100, ErrorMessage = "Şirket adı en fazla 100 karakter olabilir.")]
        public string CompanyName { get; set; }

        [Required(ErrorMessage = "Açıklama boş bırakılamaz.")]
        [StringLength(1000, ErrorMessage = "Açıklama en fazla 1000 karakter olabilir.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Çalışma türü boş bırakılamaz.")]
        [StringLength(50, ErrorMessage = "Çalışma türü en fazla 50 karakter olabilir.")]
        public string CategoryName { get; set; }

        [Required(ErrorMessage = "Başlangıç tarihi seçilmelidir.")]
        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }

        public bool IsActive { get; set; } = true;

    }
}
