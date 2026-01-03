using MediatR;

namespace eMuhasebeServer.Application.Auth.Register
{
    public sealed record RegisterCommand(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    Guid CompanyId
) : IRequest<AuthResult>;

}
