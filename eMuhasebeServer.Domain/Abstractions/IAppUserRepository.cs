using eMuhasebeServer.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace eMuhasebeServer.Domain.Abstractions
{
    public interface IAppUserRepository
    {
        Task<AppUser?> GetByIdAsync(Guid id, CancellationToken ct);
        Task AddAsync(AppUser user, CancellationToken ct);
    }

}
