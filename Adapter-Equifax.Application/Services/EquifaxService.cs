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
        _logger.LogInformation("Iniciando consulta Equifax para documento {Documento}", request.documento);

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
            _logger.LogError("Error al consultar Equifax: respuesta nula para documento {Documento}", request.documento);
            return null;
        }

        _logger.LogInformation("Consulta Equifax completada para {Documento}, TransactionId: {TransactionId}, Status: {Status}", request.documento, response.TransactionId, response.Status);

        return response;
    }
}
