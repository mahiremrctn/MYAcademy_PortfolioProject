using System.ComponentModel.DataAnnotations;

namespace MYAcademy_PortfolioProject.Entities
{
    public class Skill
    {
        public int SkillId { get; set; }

        [Required(ErrorMessage = "Yetenek adı boş bırakılamaz.")]
        [StringLength(50, ErrorMessage = "Yetenek adı en fazla 50 karakter olabilir.")]
        public string Title { get; set; }

        [StringLength(200, ErrorMessage = "Açıklama en fazla 200 karakter olabilir.")]
        public string? Description { get; set; }

        [StringLength(50, ErrorMessage = "İkon sınıfı en fazla 50 karakter olabilir.")]
        public string? IconUrl { get; set; }

        [Range(0, 100, ErrorMessage = "Seviye 0 ile 100 arasında olmalıdır.")]
        public int Level { get; set; }

        public List<SkillItem>? SkillItems { get; set; }
    }
}
