using Microsoft.AspNetCore.Http;

namespace Damaz.DTOs.ListingImage
{
    public class CreateListingImageDto
    {
        public Guid ListingId { get; set; }
        public IFormFile File { get; set; } = null!;
        public bool IsMain { get; set; } = false; // Əsas şəkil olub-olmaması
    }
}