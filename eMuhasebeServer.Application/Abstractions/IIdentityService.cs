using eMuhasebeServer.Application.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace eMuhasebeServer.Application.Abstractions
{
    public interface IIdentityService
    {
        Task<AuthResult> LoginAsync(string email, string password);
        Task<AuthResult> RegisterAsync(RegisterRequest request);
    }
}
