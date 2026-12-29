using System.Text.Json.Serialization;

namespace Adapter_Equifax.Application.DTOs;

// Modelo interno: conserva exactamente los nombres JSON enviados por Equifax.
public sealed record EquifaxProviderResponseDto(
    [property: JsonPropertyName("transactionId")] string TransactionId,
    [property: JsonPropertyName("status"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Status,
    [property: JsonPropertyName("interconnectResponse"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] EquifaxProviderInterconnectResponseDto? InterconnectResponse,
    [property: JsonPropertyName("originalTransactionId")] string? OriginalTransactionId
);

public sealed record EquifaxProviderInterconnectResponseDto(
    [property: JsonPropertyName("personalInformation"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] EquifaxProviderPersonalInformationDto? PersonalInformation,
    [property: JsonPropertyName("atributos"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] EquifaxProviderAtributosDto? Atributos,
    [property: JsonPropertyName("CodigoError"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? CodigoError,
    [property: JsonPropertyName("MensajeError"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? MensajeError
);

public sealed record EquifaxProviderPersonalInformationDto(
    [property: JsonPropertyName("documento")] string Documento,
    [property: JsonPropertyName("tipoDocumento")] string TipoDocumento,
    [property: JsonPropertyName("nombres")] string Nombres
);

public sealed record EquifaxProviderAtributosDto(
    [property: JsonPropertyName("score_telco")] decimal? ScoreTelco,
    [property: JsonPropertyName("score_final")] decimal? ScoreFinal,
    [property: JsonPropertyName("ratio_ddtc_con_dtot_rcc_avg12")] decimal? RatioDdtcConDtotRccAvg12,
    [property: JsonPropertyName("dtot_neg_max12")] decimal? DtotNegMax12,
    [property: JsonPropertyName("gasedu")] decimal? Gasedu,
    [property: JsonPropertyName("gasbeb")] decimal? Gasbeb,
    [property: JsonPropertyName("hog")] decimal? Hog,
    [property: JsonPropertyName("pred")] string? Pred,
    [property: JsonPropertyName("dtot_neg_max03")] decimal? DtotNegMax03,
    [property: JsonPropertyName("qent_sfnr_sum12")] decimal? QentSfnrSum12,
    [property: JsonPropertyName("n_edad")] decimal? NEdad,
    [property: JsonPropertyName("qent_sfnr_max12")] decimal? QentSfnrMax12,
    [property: JsonPropertyName("meses_min_fec_sis")] decimal? MesesMinFecSis,
    [property: JsonPropertyName("deuda_atraso_sfnr_max12")] decimal? DeudaAtrasoSfnrMax12,
    [property: JsonPropertyName("d07qdoc_sum12")] decimal? D07qdocSum12,
    [property: JsonPropertyName("grupos_robustos_pobreza")] decimal? GruposRobustosPobreza,
    [property: JsonPropertyName("sis_des")] string? SisDes,
    [property: JsonPropertyName("ip3")] string? Ip3,
    [property: JsonPropertyName("ddtot_con_max12")] decimal? DdtotConMax12,
    [property: JsonPropertyName("x_gradoinstruccion")] string? XGradoinstruccion,
    [property: JsonPropertyName("asd_cnt_grdt_years")] decimal? AsdCntGrdtYears,
    [property: JsonPropertyName("d12iniact_meses")] decimal? D12iniactMeses,
    [property: JsonPropertyName("segmento_riqueza")] string? SegmentoRiqueza,
    [property: JsonPropertyName("MTOT_NEGATIVO_TOTAL_SFNR")] decimal? MTotNegativoTotalSfnr,
    [property: JsonPropertyName("atr_rcc_avg12")] decimal? AtrRccAvg12,
    [property: JsonPropertyName("ratio_dtot_rcc_avg09_12")] decimal? RatioDtotRccAvg0912,
    [property: JsonPropertyName("ratio_dtot_rcc_avg03_12")] decimal? RatioDtotRccAvg0312,
    [property: JsonPropertyName("ratio_num_empr_sum09_12")] decimal? RatioNumEmprSum0912,
    [property: JsonPropertyName("ratio_num_empr_sum03_12")] decimal? RatioNumEmprSum0312,
    [property: JsonPropertyName("ratio_d07qdoc_sum09_12")] decimal? RatioD07qdocSum0912
);
