using System;
using System.ComponentModel.DataAnnotations;

namespace Damaz.DTOs.Listing
{
    public class UpdateListingDto
    {
        [Required(ErrorMessage = "Başlıq daxil edilməlidir.")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Təsvir daxil edilməlidir.")]
        public string Description { get; set; } = null!;

        public decimal Price { get; set; }

        [Required]
        public byte ListingType { get; set; }

        [Required]
        public int CategoryId { get; set; }

        public int? BreedId { get; set; }

        [Required]
        public int CityId { get; set; }

        public string? AddressDetail { get; set; }

        public byte Gender { get; set; }

        public int AgeValue { get; set; }

        public byte AgeUnit { get; set; }

        public bool IsVaccinated { get; set; }

        public bool HasPassport { get; set; }

        [Required]
        public byte Status { get; set; } // 1: Aktiv, 2: Deaktiv, 3: Satıldı
    }
}