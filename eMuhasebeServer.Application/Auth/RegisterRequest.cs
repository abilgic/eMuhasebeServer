using System;
using System.Collections.Generic;
using System.Text;

namespace eMuhasebeServer.Application.Auth
{
    public sealed class RegisterRequest
    {
        public string Email { get; init; } = default!;
        public string Password { get; init; } = default!;
        public string FirstName { get; init; } = default!;
        public string LastName { get; init; } = default!;
        public Guid CompanyId { get; init; }
    }
}
