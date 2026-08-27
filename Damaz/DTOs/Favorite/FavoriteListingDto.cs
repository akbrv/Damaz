namespace Damaz.DTOs
{
    public class FavoriteListingDto
    {
        public Guid ListingId { get; set; }
        public string Title { get; set; } // Elanın başlığı
        public decimal Price { get; set; } // Qiyməti
        public DateTime AddedAt { get; set; } // Sevimlilərə əlavə olunma tarixi
    }
}