using System;
using System.ComponentModel.DataAnnotations;

namespace Damaz.DTOs.Listing
{
    public class CreateListingDto
    {
        [Required(ErrorMessage = "Başlıq daxil edilməlidir.")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Təsvir daxil edilməlidir.")]
        public string Description { get; set; } = null!;

        public decimal Price { get; set; }

        [Required]
        public byte ListingType { get; set; } // 1: Satış, 2: Sahipləndirmə və s.

        [Required]
        public int CategoryId { get; set; }

        public int? BreedId { get; set; } // Cins (İxtiyari)

        [Required]
        public int CityId { get; set; }

        // Ərazi / Nişangah mətni (İxtiyari)
        public string? AddressDetail { get; set; }

        public byte Gender { get; set; } // 1: Erkək, 2: Dişi

        public int AgeValue { get; set; }

        public byte AgeUnit { get; set; } // 1: Ay, 2: İl

        public bool IsVaccinated { get; set; }

        public bool HasPassport { get; set; }
        public List<IFormFile>? Images { get; set; }
    }
}