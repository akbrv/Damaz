using System.ComponentModel.DataAnnotations;

namespace Damaz.DTOs.Category
{
    public class CreateCategoryDto
    {
        [Required(ErrorMessage = "Kateqoriya adı mütləqdir.")]
        [StringLength(100, ErrorMessage = "Kateqoriya adı maksimum 100 simvol ola bilər.")]
        public string Name { get; set; } = string.Empty;

        public string? IconUrl { get; set; }

        // Alt kateqoriya yaradılarkən istifadə olunacaq
        public int? ParentCategoryId { get; set; }
    }
}