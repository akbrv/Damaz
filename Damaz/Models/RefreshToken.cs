using System;

namespace Damaz.Models
{
    public class RefreshToken
    {
        // int əvəzinə Guid yazırıq
        public Guid Id { get; set; }

        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public bool IsExpired => DateTime.UtcNow >= ExpiresAt;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string CreatedByIp { get; set; } = string.Empty;

        public DateTime? RevokedAt { get; set; }
        public string? RevokedByIp { get; set; }
        public string? ReplacedByToken { get; set; }

        public bool IsActive => RevokedAt == null && !IsExpired;

        // Foreign Key -> User
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;
        public bool IsRevoked { get; set; }
        public string? ReasonRevoked { get; set; }
    }
}