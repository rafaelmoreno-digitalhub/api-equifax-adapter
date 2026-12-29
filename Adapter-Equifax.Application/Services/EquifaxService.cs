using Adapter_Equifax.Application.DTOs;
using Adapter_Equifax.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Adapter_Equifax.Application.Services;

public sealed class EquifaxService : IEquifaxService
{
    private readonly ILogger<EquifaxService> _logger;
    private readonly IEquifaxHttpService _equifaxHttpService;
    private readonly string _billTo;
    private readonly string _shipTo;

    public EquifaxService(
        ILogger<EquifaxService> logger,
        IEquifaxHttpService equifaxHttpService,
        IConfiguration configuration)
    {
        _logger = logger;
        _equifaxHttpService = equifaxHttpService;
        _billTo = configuration["ExternalServices:Equifax:BillTo"] ?? "";
        _shipTo = configuration["ExternalServices:Equifax:ShipTo"] ?? "";
    }

    public async Task<EquifaxApiResponse?> ConsultarAsync(ConsultaEquifaxRequest request, CancellationToken cancellationToken = default)
    {
        // No registrar el número de documento: el endpoint recibe PII en la query string.
        _logger.LogInformation("Iniciando consulta de información crediticia en Equifax.");

        var equifaxRequest = new EquifaxApiRequest(
            Applicants: new Applicants(
                PrimaryConsumer: new PrimaryConsumer(
                    PersonalInformation: new PersonalInformation(
                        documento: request.documento,
                        tipoDocumento: request.tipodocumento
                    )
                )
            ),
            ProductData: new ProductData(
                configuration: "Config",
                customer: "PEICWIN",
                model: "dataWIN",
                billTo: _billTo,
                shipTo: _shipTo
            )
        );

        var response = await _equifaxHttpService.ExecuteDecisionOrchestrationAsync(equifaxRequest, cancellationToken);

        if (response is null)
        {
            _logger.LogError("Equifax devolvió una respuesta nula durante la consulta crediticia.");
            return null;
        }

        _logger.LogInformation(
            "Consulta Equifax completada. TransactionId: {TransactionId}, Status: {Status}",
            response.TransactionId,
            response.Status);

        return response;
    }
}
