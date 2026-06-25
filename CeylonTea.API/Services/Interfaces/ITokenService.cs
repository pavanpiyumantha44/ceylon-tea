using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CeylonTea.API.Models.Entities;

namespace CeylonTea.API.Services.Interfaces
{
    public interface ITokenService
    {
        string GenerateAccessToken(ApplicationUser user, IList<string> roles);
        string GenerateRefreshToken();
    }
}