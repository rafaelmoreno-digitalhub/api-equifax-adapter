using Adapter_Equifax.Application.DTOs;
using Adapter_Equifax.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text;

namespace Adapter_Equifax.Application.Services;

public sealed class EquifaxTokenService : IEquifaxTokenService
{
    private readonly ILogger<EquifaxTokenService> _logger;
    private readonly IEquifaxOAuthHttpService _oauthHttpService;
    private readonly string _clientId;
    private readonly string _clientSecret;

    private string? _cachedToken;
    private DateTime _tokenExpiration;

    public EquifaxTokenService(
        ILogger<EquifaxTokenService> logger,
        IEquifaxOAuthHttpService oauthHttpService,
        IConfiguration configuration)
    {
        _logger = logger;
        _oauthHttpService = oauthHttpService;
        _clientId = configuration["ExternalServices:Equifax:ClientId"] ?? throw new InvalidOperationException("Equifax ClientId no configurado");
        _clientSecret = configuration["ExternalServices:Equifax:ClientSecret"] ?? throw new InvalidOperationException("Equifax ClientSecret no configurado");
    }

    public async Task<string> GetAccessTokenAsync(CancellationToken cancellationToken = default)
    {
        if (_cachedToken is not null && DateTime.UtcNow < _tokenExpiration)
        {
            _logger.LogDebug("Usando token en caché, expira en {Expiration}", _tokenExpiration);
            return _cachedToken;
        }

        _logger.LogInformation("Generando nuevo token de Equifax");

        var authHeader = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_clientId}:{_clientSecret}"));

        var request = new EquifaxTokenRequest(
            GrantType: "client_credentials",
            Scope: "https://api.latam.equifax.com/business/interconnect/v1/decision-orchestrations"
        );

        var response = await _oauthHttpService.GetTokenAsync(request, authHeader, cancellationToken);

        if (response is null)
        {
            _logger.LogError("Error al obtener token de Equifax: respuesta nula");
            throw new InvalidOperationException("No se pudo obtener el token de Equifax");
        }

        _cachedToken = response.AccessToken;
        _tokenExpiration = DateTime.UtcNow.AddSeconds(response.ExpiresIn - 300); // 5 minutos de margen

        _logger.LogInformation("Token generado exitosamente, expira en {Expiration}", _tokenExpiration);

        return _cachedToken;
    }
}
