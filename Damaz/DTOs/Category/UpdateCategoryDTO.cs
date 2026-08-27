using System.ComponentModel.DataAnnotations;

namespace Damaz.DTOs.Category
{
    public class UpdateCategoryDto
    {
        public int Id { get; set; } // Bunu əlavə edirik

        [Required(ErrorMessage = "Kateqoriya adı mütləqdir.")]
        [StringLength(100, ErrorMessage = "Kateqoriya adı maksimum 100 simvol ola bilər.")]
        public string Name { get; set; } = string.Empty;

        public string? IconUrl { get; set; }

        // Kateqoriyanın aid olduğu Ana Kateqoriyanı dəyişmək və ya təyin etmək üçün
        public int? ParentCategoryId { get; set; }
    }
}