using Damaz.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Damaz.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Yalnız giriş etmiş istifadəçilər
    public class FavoritesController : ControllerBase
    {
        private readonly IFavoriteService _favoriteService;

        public FavoritesController(IFavoriteService favoriteService)
        {
            _favoriteService = favoriteService;
        }

        // Token-dən UserId-ni oxumaq üçün təkmilləşdirilmiş metod
        private Guid GetUserId()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier)
                            ?? User.FindFirst("id")?.Value
                            ?? User.FindFirst(ClaimTypes.Name)?.Value;

            if (string.IsNullOrEmpty(userIdStr))
            {
                throw new UnauthorizedAccessException("Token içərisində istifadəçi ID-si tapılmadı.");
            }

            return Guid.Parse(userIdStr);
        }

        [HttpPost("{listingId}")]
        public async Task<IActionResult> AddToFavorites(Guid listingId)
        {
            try
            {
                var userId = GetUserId();
                var result = await _favoriteService.AddToFavoritesAsync(userId, listingId);

                if (!result) return BadRequest(new { message = "Bu elan artıq sevimlilərinizdədir və ya əlavə edilə bilmədi." });

                return Ok(new { message = "Elan sevimlilərə əlavə edildi." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Server xətası: " + ex.Message });
            }
        }

        [HttpDelete("{listingId}")]
        public async Task<IActionResult> RemoveFromFavorites(Guid listingId)
        {
            try
            {
                var userId = GetUserId();
                var result = await _favoriteService.RemoveFromFavoritesAsync(userId, listingId);

                if (!result) return NotFound(new { message = "Elan sevimlilərdə tapılmadı." });

                return Ok(new { message = "Elan sevimlilərdən silindi." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Server xətası: " + ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetMyFavorites()
        {
            try
            {
                var userId = GetUserId();
                var favorites = await _favoriteService.GetUserFavoritesAsync(userId);
                return Ok(favorites);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Server xətası: " + ex.Message });
            }
        }
    }
}