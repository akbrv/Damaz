using Damaz.DTOs;
using Damaz.DTOs.Login;
using Damaz.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Damaz.Services
{
    public class AuthService : IAuthService
    {
        private readonly HeyvanAlqiSatqisiContext _context;
        private readonly IConfiguration _config;

        public AuthService(HeyvanAlqiSatqisiContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto, string ipAddress)
        {
            // E-poçt ünvanının istifadədə olub-olmadığını yoxlayırıq
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                throw new Exception("Bu e-poçt ünvanı artıq qeydiyyatdan keçib.");

            // Parolu BCrypt ilə şifrələyirik
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var user = new User
            {
                Email = dto.Email,
                PasswordHash = passwordHash,
                FullName = dto.FullName,
                PhoneNumber = dto.PhoneNumber,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Qeydiyyatdan dərhal sonra avtomatik login olmaq üçün
            return await GenerateAuthResponseAsync(user, ipAddress);
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto, string ipAddress)
        {
            var user = await _context.Users
                .Include(u => u.Roles) // Rolları da gətiririk
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                throw new Exception("E-poçt və ya parol yalnışdır.");

            if (user.IsActive == false)
                throw new Exception("Hesabınız deaktiv edilib.");

            return await GenerateAuthResponseAsync(user, ipAddress);
        }

        public async Task<AuthResponseDto> RefreshTokenAsync(string token, string ipAddress)
        {
            var user = await _context.Users
                .Include(u => u.RefreshTokens)
                .Include(u => u.Roles)
                .FirstOrDefaultAsync(u => u.RefreshTokens.Any(t => t.Token == token));

            if (user == null)
                throw new Exception("Yanlış token.");

            var refreshToken = user.RefreshTokens.Single(x => x.Token == token);

            if (refreshToken.RevokedAt != null || refreshToken.ExpiresAt <= DateTime.UtcNow)
                throw new Exception("Token vaxtı bitib və ya ləğv edilib. Yenidən giriş edin.");

            // Köhnə token-i ləğv edib (Revoke) yenisini yaradırıq (Token Rotation)
            refreshToken.RevokedAt = DateTime.UtcNow;
            refreshToken.RevokedByIp = ipAddress;

            return await GenerateAuthResponseAsync(user, ipAddress);
        }

        // --- ŞƏXSİ (PRIVATE) METODLAR ---

        private async Task<AuthResponseDto> GenerateAuthResponseAsync(User user, string ipAddress)
        {
            var jwtToken = GenerateJwtToken(user);
            var refreshToken = GenerateRefreshToken(ipAddress, user.Id);

            _context.RefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync();

            var role = user.Roles.FirstOrDefault()?.Name ?? "User";

            return new AuthResponseDto
            {
                AccessToken = new JwtSecurityTokenHandler().WriteToken(jwtToken),
                RefreshToken = refreshToken.Token,
                AccessTokenExpiration = jwtToken.ValidTo,
                FullName = user.FullName,
                Role = role
            };
        }

        private JwtSecurityToken GenerateJwtToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email!),
                new Claim(ClaimTypes.Name, user.FullName)
            };

            // İstifadəçinin rollarını əlavə edirik
            if (user.Roles != null)
            {
                foreach (var role in user.Roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role.Name));
                }
            }

            // Burada ! işarəsi artırıldı ki, CS8604 xəbərdarlığı itsin
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JwtSettings:Secret"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

            var expirationDays = Convert.ToDouble(_config["JwtSettings:AccessTokenExpirationInMinutes"]);

            var token = new JwtSecurityToken(
                issuer: _config["JwtSettings:Issuer"],
                audience: _config["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expirationDays),
                signingCredentials: creds
            );

            return token;
        }

        private RefreshToken GenerateRefreshToken(string ipAddress, Guid userId)
        {
            var rngCryptoServiceProvider = RandomNumberGenerator.Create();
            var randomBytes = new byte[64];
            rngCryptoServiceProvider.GetBytes(randomBytes);

            return new RefreshToken
            {
                Token = Convert.ToBase64String(randomBytes),
                ExpiresAt = DateTime.UtcNow.AddDays(Convert.ToDouble(_config["JwtSettings:RefreshTokenExpirationInDays"])),
                CreatedAt = DateTime.UtcNow,
                CreatedByIp = ipAddress,
                UserId = userId
            };
        }
    }
}