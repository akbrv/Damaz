using Damaz.Models;
using Microsoft.EntityFrameworkCore;

namespace Damaz.Services
{
    public class ListingService : IListingService
    {
        private readonly HeyvanAlqiSatqisiContext _context;

        public ListingService(HeyvanAlqiSatqisiContext context)
        {
            _context = context;
        }

        public async Task<Listing> GetListingByIdAsync(Guid listingId)
        {
            // Elanı bazadan axtarırıq
            var listing = await _context.Listings.FirstOrDefaultAsync(l => l.Id == listingId);

            if (listing == null)
            {
                // Elan tapılmadısa null qaytarırıq (və ya Exception ata bilərsən)
                return null;
            }

            // BAXIŞ SAYINI ARTIRIRIQ
            listing.ViewCount += 1;

            // Dəyişikliyi bazada yadda saxlayırıq
            await _context.SaveChangesAsync();

            return listing;
        }
    }
}