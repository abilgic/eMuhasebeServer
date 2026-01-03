using System;
using System.Collections.Generic;
using System.Text;

namespace eMuhasebeServer.Application.Auth
{
    public sealed class AuthResult
    {
        public bool IsSuccess { get; }
        public string? Token { get; }
        public string? Error { get; }

        private AuthResult(bool isSuccess, string? token, string? error)
        {
            IsSuccess = isSuccess;
            Token = token;
            Error = error;
        }

        public static AuthResult Success(string token)
            => new(true, token, null);

        public static AuthResult Fail(string error)
            => new(false, null, error);
    }
}
