namespace Damaz.DTOs.ListingImage
{
    public class ListingImageDto
    {
        public Guid Id { get; set; }
        public Guid ListingId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsMain { get; set; }
    }
}