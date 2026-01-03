using eMuhasebeServer.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace eMuhasebeServer.Infrastructure.Context
{
    public sealed class AppDbContext : IdentityDbContext<AppIdentityUser, IdentityRole<Guid>, Guid>
    {
        public DbSet<AppUser> AppUsers => Set<AppUser>();

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }
    }


}
