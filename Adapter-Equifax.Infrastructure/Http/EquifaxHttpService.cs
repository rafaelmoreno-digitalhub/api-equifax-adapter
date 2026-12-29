using Adapter_Equifax.Application.DTOs;
using Adapter_Equifax.Application.Interfaces;
using Adapter_Equifax.Infrastructure.Http;
using RestSharp;

namespace Adapter_Equifax.Infrastructure.Http;

public sealed class EquifaxHttpService : HttpServiceBase, IEquifaxHttpService
{
    private readonly IEquifaxTokenService _tokenService;
    private readonly string _orchestrationEndpoint;

    public EquifaxHttpService(string baseUrl, string orchestrationEndpoint, IEquifaxTokenService tokenService) : base(baseUrl)
    {
        _tokenService = tokenService;
        _orchestrationEndpoint = orchestrationEndpoint;
    }

    public async Task<EquifaxProviderResponseDto?> ExecuteDecisionOrchestrationAsync(EquifaxApiRequest request, CancellationToken cancellationToken = default)
    {
        var token = await _tokenService.GetAccessTokenAsync(cancellationToken);

        // El gateway de Equifax responde 406 si Accept no es */* y el Content-Type
        // lleva charset; RestSharp envía ambos por defecto, así que se sobreescriben.
        var restRequest = new RestRequest(_orchestrationEndpoint)
            { Method = Method.Post }
            .AddHeader("Authorization", $"Bearer {token}")
            .AddJsonBody(request)
            .AddHeader("Accept", "*/*")
            .AddHeader("Content-Type", "application/json");

        return await _client.PostAsync<EquifaxProviderResponseDto>(restRequest, cancellationToken);
    }
}
