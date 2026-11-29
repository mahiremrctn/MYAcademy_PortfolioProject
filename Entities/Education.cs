using System.ComponentModel.DataAnnotations;

namespace MYAcademy_PortfolioProject.Entities
{
    public class Education
    {
        public int EducationId { get; set; }

        [Required(ErrorMessage = "Derece boş bırakılamaz.")]
        [StringLength(50, ErrorMessage = "Derece en fazla 50 karakter olabilir.")]
        public string Degree { get; set; }

        [Required(ErrorMessage = "Bölüm adı boş bırakılamaz.")]
        [StringLength(150, ErrorMessage = "Bölüm adı en fazla 150 karakter olabilir.")]
        public string Department { get; set; }

        [Required(ErrorMessage = "Okul adı boş bırakılamaz.")]
        [StringLength(150, ErrorMessage = "Okul adı en fazla 150 karakter olabilir.")]
        public string SchoolName { get; set; }

        [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Başlangıç tarihi seçilmelidir.")]
        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }

        public bool IsActive { get; set; } = true;
    }
}   
