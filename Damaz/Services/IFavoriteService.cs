using Damaz.DTOs;

namespace Damaz.Services
{
    public interface IFavoriteService
    {
        // Elanı sevimlilərə əlavə etmək
        Task<bool> AddToFavoritesAsync(Guid userId, Guid listingId);

        // Elanı sevimlilərdən çıxarmaq
        Task<bool> RemoveFromFavoritesAsync(Guid userId, Guid listingId);

        // İstifadəçinin sevimlilər siyahısını gətirmək
        Task<List<FavoriteListingDto>> GetUserFavoritesAsync(Guid userId);
    }
}