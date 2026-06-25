using CeylonTea.API.Services.Implementations;
using CeylonTea.API.Services.Interfaces;

namespace CeylonTea.API.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ITokenService, TokenService>();

        return services;
    }
}