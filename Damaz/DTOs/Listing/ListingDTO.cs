using System;
using System.Collections.Generic;
using Damaz.DTOs.ListingImage;

namespace Damaz.DTOs.Listing
{
    public class ListingDto
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        // YENİ ƏLAVƏ EDİLƏN SAHƏLƏR (Satıcı adı və nömrəsi)
        public string? SellerName { get; set; }
        public string? PhoneNumber { get; set; }

        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = null!;

        public int? BreedId { get; set; }

        public int CityId { get; set; }

        public string CityName { get; set; } = null!;

        public string? AddressDetail { get; set; }

        public string Title { get; set; } = null!;

        public string Description { get; set; } = null!;

        public byte ListingType { get; set; }

        public decimal Price { get; set; }

        public byte Gender { get; set; }

        public int AgeValue { get; set; }

        public byte AgeUnit { get; set; }

        public bool IsVaccinated { get; set; }

        public bool HasPassport { get; set; }

        public int ViewCount { get; set; }

        public byte Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public List<ListingImageDto> Images { get; set; } = new List<ListingImageDto>();
    }
}