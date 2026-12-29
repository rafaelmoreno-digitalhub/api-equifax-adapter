using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Adapter_Equifax.Application.Interfaces;
using Adapter_Equifax.Application.Services;

namespace Adapter_Equifax.Application;

/// <summary>
/// Registro de dependencias de la capa Application.
/// Llamar desde Program.cs: builder.Services.AddApplication()
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Escanea y registra todos los validadores del assembly de Application.
        // Apunta al assembly por la clase contenedora (DependencyInjection), no por
        // un validador concreto — así no hay dependencia de ninguna clase específica.
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddScoped<IEquifaxService, EquifaxService>();
        // Singleton: el servicio cachea el token de Equifax entre requests.
        services.AddSingleton<IEquifaxTokenService, EquifaxTokenService>();
        return services;
    }
}
