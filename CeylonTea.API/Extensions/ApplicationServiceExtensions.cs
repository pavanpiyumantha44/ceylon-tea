using CeylonTea.API.Repositories.Implementations;
using CeylonTea.API.Repositories.Interfaces;
using CeylonTea.API.Services.Implementations;
using CeylonTea.API.Services.Interfaces;
using CeylonTea.API.Validators;
using FluentValidation;
using FluentValidation.AspNetCore;

namespace CeylonTea.API.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IWorkerService, WorkerService>();

        services.AddScoped<IWorkerRepository, WorkerRepository>();

        services.AddFluentValidationAutoValidation();
        services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();

        return services;
    }
}