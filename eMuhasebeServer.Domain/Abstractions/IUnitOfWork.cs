using System;
using System.Collections.Generic;
using System.Text;

namespace eMuhasebeServer.Domain.Abstractions
{
    public interface IUnitOfWork
    {
        // Değişiklikleri veritabanına kaydetmek için standart metot
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }

}
