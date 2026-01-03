using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace eMuhasebeServer.Infrastructure.Context
{
    public sealed class AppIdentityUser : IdentityUser<Guid>
    {
        public Guid DomainUserId { get; set; }
    }

}
