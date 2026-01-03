using eMuhasebeServer.Application.Abstractions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace eMuhasebeServer.Application.Auth.Login
{
    public sealed record LoginCommand(
    string Email,
    string Password
    ) : IRequest<AuthResult>;

    public sealed class LoginCommandHandler
    : IRequestHandler<LoginCommand, AuthResult>
    {
        private readonly IIdentityService _identityService;

        public LoginCommandHandler(IIdentityService identityService)
        {
            _identityService = identityService;
        }

        public async Task<AuthResult> Handle(
            LoginCommand request,
            CancellationToken cancellationToken)
        {
            return await _identityService.LoginAsync(
                request.Email,
                request.Password);
        }
    }

}
