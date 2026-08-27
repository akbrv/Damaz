using Damaz.Models; // Context və Modellərin olduğu qovluq
using Damaz.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Damaz.Services
{
    public class FavoriteService : IFavoriteService
    {
        private readonly HeyvanAlqiSatqisiContext _context;

        public FavoriteService(HeyvanAlqiSatqisiContext context)
        {
            _context = context;
        }

        public async Task<bool> AddToFavoritesAsync(Guid userId, Guid listingId)
        {
            // Bu elan artıq sevimlilərdə varmı deyə yoxlayırıq
            bool exists = await _context.Favorites
                .AnyAsync(f => f.UserId == userId && f.ListingId == listingId);

            if (exists) return false; // Artıq varsa, əlavə etmirik

            var favorite = new Favorite
            {
                UserId = userId,
                ListingId = listingId,
                CreatedAt = DateTime.UtcNow
            };

            await _context.Favorites.AddAsync(favorite);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveFromFavoritesAsync(Guid userId, Guid listingId)
        {
            var favorite = await _context.Favorites
                .FirstOrDefaultAsync(f => f.UserId == userId && f.ListingId == listingId);

            if (favorite == null) return false; // Tapılmadısa, silinəcək bir şey yoxdur

            _context.Favorites.Remove(favorite);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<FavoriteListingDto>> GetUserFavoritesAsync(Guid userId)
        {
            // İstifadəçinin sevimlilərini elan məlumatları ilə birlikdə gətiririk
            return await _context.Favorites
                .Where(f => f.UserId == userId)
                .Select(f => new FavoriteListingDto
                {
                    ListingId = f.ListingId,
                    Title = f.Listing.Title, // Listing modelindəki xüsusiyyətlərinə uyğun adları düzəldərsən
                    Price = f.Listing.Price,
                    AddedAt = f.CreatedAt
                })
                .ToListAsync();
        }
    }
}