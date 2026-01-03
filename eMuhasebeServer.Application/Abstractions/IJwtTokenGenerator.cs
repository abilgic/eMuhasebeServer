using System;
using System.Collections.Generic;
using System.Text;

namespace eMuhasebeServer.Application.Abstractions
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(
            Guid identityUserId,
            Guid domainUserId,
            Guid companyId,
            IEnumerable<string> roles);
    }
}
