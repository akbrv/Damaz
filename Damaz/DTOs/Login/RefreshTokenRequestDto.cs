using System.ComponentModel.DataAnnotations;

namespace Damaz.DTOs
{
    public class RefreshTokenRequestDto
    {
        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }
}