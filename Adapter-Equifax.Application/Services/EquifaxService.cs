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

        var providerResponse = await _equifaxHttpService.ExecuteDecisionOrchestrationAsync(equifaxRequest, cancellationToken);

        if (providerResponse is null)
        {
            _logger.LogError("Equifax devolvió una respuesta nula durante la consulta crediticia.");
            return null;
        }

        _logger.LogInformation(
            "Consulta Equifax completada. TransactionId: {TransactionId}, Status: {Status}",
            providerResponse.TransactionId,
            providerResponse.Status);

        return MapToPublicResponse(providerResponse);
    }

    private static EquifaxApiResponse MapToPublicResponse(EquifaxProviderResponseDto source)
    {
        var interconnect = source.InterconnectResponse;

        return new EquifaxApiResponse(
            TransactionId: source.TransactionId,
            Status: source.Status,
            OriginalTransactionId: source.OriginalTransactionId,
            InterconnectResponse: interconnect is null ? null : new InterconnectResponseDto(
                PersonalInformation: interconnect.PersonalInformation is null ? null : new PersonalInformationResponseDto(
                    Documento: interconnect.PersonalInformation.Documento,
                    TipoDocumento: interconnect.PersonalInformation.TipoDocumento,
                    Nombres: interconnect.PersonalInformation.Nombres),
                Atributos: interconnect.Atributos is null ? null : MapAttributes(interconnect.Atributos),
                CodigoError: interconnect.CodigoError,
                MensajeError: interconnect.MensajeError));
    }

    private static AtributosDto MapAttributes(EquifaxProviderAtributosDto source) => new(
        ScoreTelco: source.ScoreTelco,
        ScoreFinal: source.ScoreFinal,
        RatioDdtcConDtotRccAvg12: source.RatioDdtcConDtotRccAvg12,
        DtotNegMax12: source.DtotNegMax12,
        Gasedu: source.Gasedu,
        Gasbeb: source.Gasbeb,
        Hog: source.Hog,
        Pred: source.Pred,
        DtotNegMax03: source.DtotNegMax03,
        QentSfnrSum12: source.QentSfnrSum12,
        NEdad: source.NEdad,
        QentSfnrMax12: source.QentSfnrMax12,
        MesesMinFecSis: source.MesesMinFecSis,
        DeudaAtrasoSfnrMax12: source.DeudaAtrasoSfnrMax12,
        D07qdocSum12: source.D07qdocSum12,
        GruposRobustosPobreza: source.GruposRobustosPobreza,
        SisDes: source.SisDes,
        Ip3: source.Ip3,
        DdtotConMax12: source.DdtotConMax12,
        XGradoinstruccion: source.XGradoinstruccion,
        AsdCntGrdtYears: source.AsdCntGrdtYears,
        D12iniactMeses: source.D12iniactMeses,
        SegmentoRiqueza: source.SegmentoRiqueza,
        MTotNegativoTotalSfnr: source.MTotNegativoTotalSfnr,
        AtrRccAvg12: source.AtrRccAvg12,
        RatioDtotRccAvg0912: source.RatioDtotRccAvg0912,
        RatioDtotRccAvg0312: source.RatioDtotRccAvg0312,
        RatioNumEmprSum0912: source.RatioNumEmprSum0912,
        RatioNumEmprSum0312: source.RatioNumEmprSum0312,
        RatioD07qdocSum0912: source.RatioD07qdocSum0912);
}
