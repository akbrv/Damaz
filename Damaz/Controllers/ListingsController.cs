using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Damaz.Models;
using Damaz.DTOs.Listing;
using AutoMapper;
using Ganss.Xss;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Damaz.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ListingsController : ControllerBase
    {
        private readonly HeyvanAlqiSatqisiContext _context;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;

        public ListingsController(HeyvanAlqiSatqisiContext context, IMapper mapper, IWebHostEnvironment env)
        {
            _context = context;
            _mapper = mapper;
            _env = env;
        }

        // Token-dən UserId-ni oxumaq üçün köməkçi metod
        private Guid? GetCurrentUserId()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (Guid.TryParse(userIdStr, out var userId))
            {
                return userId;
            }
            return null;
        }

        private Guid GetUserId()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.Parse(userIdStr!);
        }

        // İstifadəçinin öz elanlarını gətir
        [HttpGet("my")]
        [Authorize]
        public async Task<IActionResult> GetMyListings()
        {
            var userId = GetUserId();

            var listings = await _context.Listings
                .Include(l => l.Category)
                .Include(l => l.City)
                .Include(l => l.User)
                .Include(l => l.ListingImages)
                .Where(l => l.UserId == userId)
                .ToListAsync();

            var listingsDto = _mapper.Map<IEnumerable<ListingDto>>(listings);

            return Ok(listingsDto);
        }

        // 1. Bütün elanları gətir (Hər kəsə açıqdır)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ListingDto>>> GetListings()
        {
            var listings = await _context.Listings
                .Include(l => l.Category)
                .Include(l => l.City)
                .Include(l => l.User)
                .Include(l => l.ListingImages)
                .ToListAsync();

            var listingsDto = _mapper.Map<IEnumerable<ListingDto>>(listings);

            return Ok(listingsDto);
        }

        // 2. İD-yə görə tək elan gətir (YENİLƏNDİ: Baxış sayı avtomatik artırılır)
        [HttpGet("{id}")]
        public async Task<ActionResult<ListingDto>> GetListing(Guid id)
        {
            var listing = await _context.Listings
                .Include(l => l.Category)
                .Include(l => l.City)
                .Include(l => l.User)
                .Include(l => l.ListingImages)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (listing == null)
                return NotFound("Elan tapılmadı.");

            var currentUserId = GetCurrentUserId();

            // MƏNTİQ: Əgər elana baxan şəxs elanın sahibi deyilsə (və ya daxil olmamış qonaqdırsa), baxış sayını 1 artırırıq
            if (currentUserId == null || listing.UserId != currentUserId.Value)
            {
                listing.ViewCount += 1;
                await _context.SaveChangesAsync();
            }

            var listingDto = _mapper.Map<ListingDto>(listing);

            return Ok(listingDto);
        }

        // 3. Yeni elan yarat
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<ListingDto>> CreateListing([FromForm] CreateListingDto dto)
        {
            var sanitizer = new HtmlSanitizer();

            if (!string.IsNullOrEmpty(dto.Title)) dto.Title = sanitizer.Sanitize(dto.Title);
            if (!string.IsNullOrEmpty(dto.Description)) dto.Description = sanitizer.Sanitize(dto.Description);
            if (!string.IsNullOrEmpty(dto.AddressDetail)) dto.AddressDetail = sanitizer.Sanitize(dto.AddressDetail);

            var listing = _mapper.Map<Listing>(dto);

            // Sistem tərəfindən təyin edilən dəyərlər
            listing.CreatedAt = DateTime.UtcNow;
            listing.Status = 1;
            listing.Id = Guid.NewGuid();
            listing.UserId = GetUserId();
            listing.ViewCount = 0;

            // ŞƏKİLLƏRİN FİZİKİ OLARAQ SERVERƏ VƏ BAZAYA YAZILMASI
            if (dto.Images != null && dto.Images.Count > 0)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "uploads");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                foreach (var file in dto.Images)
                {
                    if (file.Length > 0)
                    {
                        var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(file.FileName);
                        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(fileStream);
                        }

                        var listingImage = new ListingImage
                        {
                            Id = Guid.NewGuid(),
                            ListingId = listing.Id,
                            ImageUrl = $"{Request.Scheme}://{Request.Host}/uploads/{uniqueFileName}",
                        };

                        listing.ListingImages.Add(listingImage);
                    }
                }
            }

            _context.Listings.Add(listing);
            await _context.SaveChangesAsync();

            var createdListing = await _context.Listings
                .Include(l => l.Category)
                .Include(l => l.City)
                .Include(l => l.User)
                .Include(l => l.ListingImages)
                .FirstOrDefaultAsync(l => l.Id == listing.Id);

            var resultDto = _mapper.Map<ListingDto>(createdListing);

            return CreatedAtAction(nameof(GetListing), new { id = listing.Id }, resultDto);
        }

        // 4. Elanı yenilə
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateListing(Guid id, [FromForm] UpdateListingDto dto)
        {
            var listing = await _context.Listings.FindAsync(id);

            if (listing == null)
                return NotFound("Elan tapılmadı.");

            if (listing.UserId != GetUserId())
                return Forbid("Bu elanı yeniləmək üçün icazəniz yoxdur.");

            var sanitizer = new HtmlSanitizer();

            if (!string.IsNullOrEmpty(dto.Title)) dto.Title = sanitizer.Sanitize(dto.Title);
            if (!string.IsNullOrEmpty(dto.Description)) dto.Description = sanitizer.Sanitize(dto.Description);
            if (!string.IsNullOrEmpty(dto.AddressDetail)) dto.AddressDetail = sanitizer.Sanitize(dto.AddressDetail);

            _mapper.Map(dto, listing);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // 5. Elanı sil
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteListing(Guid id)
        {
            var listing = await _context.Listings.FindAsync(id);

            if (listing == null)
                return NotFound("Elan tapılmadı.");

            if (listing.UserId != GetUserId())
                return Forbid("Bu elanı silmək üçün icazəniz yoxdur.");

            _context.Listings.Remove(listing);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}