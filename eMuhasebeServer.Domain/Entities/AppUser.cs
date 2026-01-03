using System;
using System.Collections.Generic;
using System.Text;

namespace eMuhasebeServer.Domain.Entities
{
    public sealed class AppUser : Entity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        public string FullName => $"{FirstName} {LastName}";

        public string Email { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;
        public string? PasswordSalt { get; set; }

        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpires { get; set; }
        public Guid CompanyId { get; set; }
    }

}
