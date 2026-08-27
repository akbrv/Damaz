using AutoMapper;
using Damaz.DTOs.ListingImage;
using Damaz.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Damaz.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ListingImagesController : ControllerBase
    {
        private readonly HeyvanAlqiSatqisiContext _context;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;

        public ListingImagesController(HeyvanAlqiSatqisiContext context, IMapper mapper, IWebHostEnvironment env)
        {
            _context = context;
            _mapper = mapper;
            _env = env;
        }

        // POST: api/ListingImages/upload
        [HttpPost("upload")]
        public async Task<IActionResult> UploadImage([FromForm] CreateListingImageDto dto)
        {
            // 1. Elanın varlığını yoxlayırıq
            var listing = await _context.Listings.FindAsync(dto.ListingId);
            if (listing == null)
            {
                return NotFound("Daxil edilən ListingId-yə uyğun elan tapılmadı.");
            }

            // 2. Faylın daxil edilib-edilmədiyini yoxlayırıq
            if (dto.File == null || dto.File.Length == 0)
            {
                return BadRequest("Zəhmət olmasa şəkil faylı seçin.");
            }

            // 3. wwwroot/uploads papkasının yolunu təyin edirik
            string uploadsFolder = Path.Combine(_env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "uploads");

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            // 4. Şəkil üçün unikal ad generasiya edirik (Nümunə: a1b2c3d4.jpg)
            string fileExtension = Path.GetExtension(dto.File.FileName);
            string uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            // 5. Faylı serverin diskinə yazırıq
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await dto.File.CopyToAsync(stream);
            }

            // 6. Database üçün şəklin Nisbi Yolunu (Relative Path) hazırlayırıq
            string relativePath = $"/uploads/{uniqueFileName}";

            // 7. YENİ MƏNTİQ: Əgər bu elana aid başqa şəkil yoxdursa, bu əsas şəkil (IsMain = true) olur.
            bool hasAnyImage = await _context.ListingImages.AnyAsync(img => img.ListingId == dto.ListingId);

            var listingImage = new ListingImage
            {
                Id = Guid.NewGuid(),
                ListingId = dto.ListingId,
                ImageUrl = relativePath, // ImagePath yerinə ImageUrl yazırıq
                IsMain = !hasAnyImage // YENİ: Əgər şəkil yoxdursa true, varsa false olacaq. (dto.IsMain-i ləğv etdik)
            };

            _context.ListingImages.Add(listingImage);
            await _context.SaveChangesAsync();

            var resultDto = _mapper.Map<ListingImageDto>(listingImage);
            return Ok(resultDto);
        }
    }
}