using eMuhasebeServer.Application.Abstractions;
using eMuhasebeServer.Application.Auth;
using eMuhasebeServer.Domain.Entities;
using eMuhasebeServer.Infrastructure.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Data;
namespace eMuhasebeServer.Infrastructure.Services
{
    public sealed class IdentityService : IIdentityService
    {
        private readonly UserManager<AppIdentityUser> _userManager;
        private readonly IJwtTokenGenerator _jwt;
        private readonly AppDbContext _context;
        public IdentityService(AppDbContext context, UserManager<AppIdentityUser> userManager, IJwtTokenGenerator jwt)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _jwt = jwt;
        }

        public async Task<AuthResult> LoginAsync(string email, string password)
        {
            var identityUser = await _userManager.FindByEmailAsync(email);
            if (identityUser is null)
                return AuthResult.Fail("Invalid credentials");

            var isValid = await _userManager.CheckPasswordAsync(identityUser, password);
            if (!isValid)
                return AuthResult.Fail("Invalid credentials");

            var domainUser = await _context.AppUsers
                .FirstAsync(x => x.Id == identityUser.DomainUserId);
            if (domainUser is null)
                return AuthResult.Fail("User profile not found");
            
            await _userManager.AddToRoleAsync(identityUser, "User");

            var roles = await _userManager.GetRolesAsync(identityUser);

            var token = _jwt.GenerateToken(
                        identityUser.Id,
                        domainUser.Id,
                        domainUser.CompanyId,
                        roles);
            return AuthResult.Success(token);
        }

        public async Task<AuthResult> RegisterAsync(RegisterRequest request)
        {
            var identityUser = new AppIdentityUser
            {
                UserName = request.Email,
                Email = request.Email
            };

            var createResult = await _userManager.CreateAsync(
                identityUser,
                request.Password);

            if (!createResult.Succeeded)
            {
                var error = createResult.Errors.First().Description;
                return AuthResult.Fail(error);
            }

            var domainUser = new AppUser
            {
                Id = Guid.NewGuid(),
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                CompanyId = request.CompanyId
            };

            identityUser.DomainUserId = domainUser.Id;

            _context.AppUsers.Add(domainUser);
            await _context.SaveChangesAsync();

            var token = _jwt.GenerateToken(
                identityUser.Id,
                domainUser.Id,
                domainUser.CompanyId,
                Array.Empty<string>());

            return AuthResult.Success(token);
        }

    }

}
