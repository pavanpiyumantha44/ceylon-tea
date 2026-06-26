using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CeylonTea.API.Models.DTOs.Auth;

namespace CeylonTea.API.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponse> LoginAsync(LoginRequest request);
        Task<AuthResponse> RegisterAsync(RegisterRequest request);
        Task<AuthResponse> RefreshTokenAsync(RefreshTokenRequest request);
        Task LogoutAsync(string userId);
    }
}