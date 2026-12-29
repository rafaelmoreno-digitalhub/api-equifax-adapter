using Adapter_Equifax.Application.DTOs;
using Adapter_Equifax.Application.Interfaces;
using Adapter_Equifax.Infrastructure.Http;
using RestSharp;

namespace Adapter_Equifax.Infrastructure.Http;

public sealed class EquifaxOAuthHttpService : HttpServiceBase, IEquifaxOAuthHttpService
{
    private readonly string _tokenEndpoint;

    public EquifaxOAuthHttpService(string baseUrl, string tokenEndpoint) : base(baseUrl)
    {
        _tokenEndpoint = tokenEndpoint;
    }

    public async Task<EquifaxTokenResponse?> GetTokenAsync(EquifaxTokenRequest request, string authHeader, CancellationToken cancellationToken = default)
    {
        // El endpoint /v2/oauth/token de Equifax exige application/x-www-form-urlencoded
        // (estándar OAuth2); con application/json responde invalid_request.
        var body = $"grant_type={Uri.EscapeDataString(request.GrantType)}&scope={Uri.EscapeDataString(request.Scope)}";

        var restRequest = new RestRequest(_tokenEndpoint)
            .AddHeader("Authorization", $"Basic {authHeader}")
            .AddStringBody(body, ContentType.FormUrlEncoded);

        return await _client.PostAsync<EquifaxTokenResponse>(restRequest, cancellationToken);
    }
}
