using eMuhasebeServer.Application.Abstractions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace eMuhasebeServer.Application.Auth.Register
{

    public sealed class RegisterCommandHandler
    : IRequestHandler<RegisterCommand, AuthResult>
    {
        private readonly IIdentityService _identityService;

        public RegisterCommandHandler(IIdentityService identityService)
        {
            _identityService = identityService;
        }

        public async Task<AuthResult> Handle(
            RegisterCommand request,
            CancellationToken cancellationToken)
        {
            var registerRequest = new RegisterRequest
            {
                Email = request.Email,
                Password = request.Password,
                FirstName = request.FirstName,
                LastName = request.LastName,
                CompanyId = request.CompanyId
            };

            return await _identityService.RegisterAsync(registerRequest);
        }
    }

}
