using Damaz.DTOs;
using Damaz.DTOs.Login;
using Damaz.Services;
using Damaz.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.Threading.Tasks;
using System;
using Microsoft.EntityFrameworkCore; // Əlavə olundu: CountAsync işləməsi üçün

namespace Damaz.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly HeyvanAlqiSatqisiContext _context;

        public AuthController(IAuthService authService, HeyvanAlqiSatqisiContext context)
        {
            _authService = authService;
            _context = context;
        }

        private string GetIpAddress()
        {
            if (Request.Headers.ContainsKey("X-Forwarded-For"))
                return Request.Headers["X-Forwarded-For"].ToString();
            else
                return HttpContext.Connection.RemoteIpAddress?.MapToIPv4().ToString() ?? "0.0.0.0";
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto request)
        {
            var ipAddress = GetIpAddress();
            var result = await _authService.RegisterAsync(request, ipAddress);
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto request)
        {
            var ipAddress = GetIpAddress();
            var result = await _authService.LoginAsync(request, ipAddress);
            return Ok(result);
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto request)
        {
            var ipAddress = GetIpAddress();
            var result = await _authService.RefreshTokenAsync(request.RefreshToken, ipAddress);
            return Ok(result);
        }

        // YENİLƏNDİ: Dashboard üçün profil və statistika məlumatlarını qaytaran endpoint
        [HttpGet("get-profile")]
        [Authorize]
        public async Task<IActionResult> GetProfile()
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdString)) return Unauthorized();

            var userId = Guid.Parse(userIdString);

            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound("İstifadəçi tapılmadı");

            // Bazadan aktiv elanların sayını tapırıq (Status == 1 aktiv kimi fərz edilir)
            var activeListingsCount = await _context.Listings
                .CountAsync(l => l.UserId == userId && l.Status == 1);

            // Favoritlərin sayı (Favorit cədvəli yaradılana qədər 0 qaytarır)
            var favoritesCount = 0;

            return Ok(new
            {
                fullName = user.FullName,
                email = user.Email,
                activeListingsCount = activeListingsCount,
                favoritesCount = favoritesCount
            });
        }
    }
}