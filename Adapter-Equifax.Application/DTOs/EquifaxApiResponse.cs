using System.Text.Json.Serialization;

namespace Adapter_Equifax.Application.DTOs;

// Contrato público del adaptador: nombres JSON camelCase independientes del proveedor.
public sealed record EquifaxApiResponse(
    [property: JsonPropertyName("transactionId")] string TransactionId,
    [property: JsonPropertyName("status"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Status,
    [property: JsonPropertyName("interconnectResponse"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] InterconnectResponseDto? InterconnectResponse,
    [property: JsonPropertyName("originalTransactionId"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? OriginalTransactionId
);

public sealed record InterconnectResponseDto(
    [property: JsonPropertyName("personalInformation"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] PersonalInformationResponseDto? PersonalInformation,
    [property: JsonPropertyName("atributos"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] AtributosDto? Atributos,
    [property: JsonPropertyName("codigoError"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? CodigoError,
    [property: JsonPropertyName("mensajeError"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? MensajeError
);

public sealed record PersonalInformationResponseDto(
    [property: JsonPropertyName("documento")] string Documento,
    [property: JsonPropertyName("tipoDocumento")] string TipoDocumento,
    [property: JsonPropertyName("nombres")] string Nombres
);

public sealed record AtributosDto(
    [property: JsonPropertyName("scoreTelco")] decimal? ScoreTelco,
    [property: JsonPropertyName("scoreFinal")] decimal? ScoreFinal,
    [property: JsonPropertyName("ratioDdtcConDtotRccAvg12")] decimal? RatioDdtcConDtotRccAvg12,
    [property: JsonPropertyName("dtotNegMax12")] decimal? DtotNegMax12,
    [property: JsonPropertyName("gasedu")] decimal? Gasedu,
    [property: JsonPropertyName("gasbeb")] decimal? Gasbeb,
    [property: JsonPropertyName("hog")] decimal? Hog,
    [property: JsonPropertyName("pred")] string? Pred,
    [property: JsonPropertyName("dtotNegMax03")] decimal? DtotNegMax03,
    [property: JsonPropertyName("qentSfnrSum12")] decimal? QentSfnrSum12,
    [property: JsonPropertyName("nEdad")] decimal? NEdad,
    [property: JsonPropertyName("qentSfnrMax12")] decimal? QentSfnrMax12,
    [property: JsonPropertyName("mesesMinFecSis")] decimal? MesesMinFecSis,
    [property: JsonPropertyName("deudaAtrasoSfnrMax12")] decimal? DeudaAtrasoSfnrMax12,
    [property: JsonPropertyName("d07qdocSum12")] decimal? D07qdocSum12,
    [property: JsonPropertyName("gruposRobustosPobreza")] decimal? GruposRobustosPobreza,
    [property: JsonPropertyName("sisDes")] string? SisDes,
    [property: JsonPropertyName("ip3")] string? Ip3,
    [property: JsonPropertyName("ddtotConMax12")] decimal? DdtotConMax12,
    [property: JsonPropertyName("xGradoinstruccion")] string? XGradoinstruccion,
    [property: JsonPropertyName("asdCntGrdtYears")] decimal? AsdCntGrdtYears,
    [property: JsonPropertyName("d12iniactMeses")] decimal? D12iniactMeses,
    [property: JsonPropertyName("segmentoRiqueza")] string? SegmentoRiqueza,
    [property: JsonPropertyName("mTOTNEGATIVOTOTALSFNR")] decimal? MTotNegativoTotalSfnr,
    [property: JsonPropertyName("atrRccAvg12")] decimal? AtrRccAvg12,
    [property: JsonPropertyName("ratioDtotRccAvg0912")] decimal? RatioDtotRccAvg0912,
    [property: JsonPropertyName("ratioDtotRccAvg0312")] decimal? RatioDtotRccAvg0312,
    [property: JsonPropertyName("ratioNumEmprSum0912")] decimal? RatioNumEmprSum0912,
    [property: JsonPropertyName("ratioNumEmprSum0312")] decimal? RatioNumEmprSum0312,
    [property: JsonPropertyName("ratioD07qdocSum0912")] decimal? RatioD07qdocSum0912
);
