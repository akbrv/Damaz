using Damaz.Models;

namespace Damaz.Services
{
    public interface IListingService
    {
        // Elanın detallarını gətirmək və baxış sayını artırmaq üçün metod
        Task<Listing> GetListingByIdAsync(Guid listingId);

        // Gələcəkdə bura bütün elanları gətirən (GetAllListingsAsync) metodlar da əlavə edəcəksən
    }
}