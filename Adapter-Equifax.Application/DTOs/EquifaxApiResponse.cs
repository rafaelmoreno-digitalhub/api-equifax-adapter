using System.Text.Json.Serialization;

namespace Adapter_Equifax.Application.DTOs;

public sealed record EquifaxApiResponse(
    [property: JsonPropertyName("transactionId")] string TransactionId,
    [property: JsonPropertyName("status"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Status,
    [property: JsonPropertyName("interconnectResponse"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] InterconnectResponseDto? InterconnectResponse,
    [property: JsonPropertyName("originalTransactionId")] string? OriginalTransactionId
);

public sealed record InterconnectResponseDto(
    [property: JsonPropertyName("personalInformation"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] PersonalInformationResponseDto? personalInformation,
    [property: JsonPropertyName("atributos"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] AtributosDto? atributos,
    [property: JsonPropertyName("CodigoError"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? CodigoError,
    [property: JsonPropertyName("MensajeError"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? MensajeError
);

public sealed record PersonalInformationResponseDto(
    [property: JsonPropertyName("documento")] string documento,
    [property: JsonPropertyName("tipoDocumento")] string tipoDocumento,
    [property: JsonPropertyName("nombres")] string nombres
);

public sealed record AtributosDto(
    [property: JsonPropertyName("score_telco")] decimal? score_telco,
    [property: JsonPropertyName("score_final")] decimal? score_final,
    [property: JsonPropertyName("ratio_ddtc_con_dtot_rcc_avg12")] decimal? ratio_ddtc_con_dtot_rcc_avg12,
    [property: JsonPropertyName("dtot_neg_max12")] decimal? dtot_neg_max12,
    [property: JsonPropertyName("gasedu")] decimal? gasedu,
    [property: JsonPropertyName("gasbeb")] decimal? gasbeb,
    [property: JsonPropertyName("hog")] decimal? hog,
    [property: JsonPropertyName("pred")] string? pred,
    [property: JsonPropertyName("dtot_neg_max03")] decimal? dtot_neg_max03,
    [property: JsonPropertyName("qent_sfnr_sum12")] decimal? qent_sfnr_sum12,
    [property: JsonPropertyName("n_edad")] decimal? n_edad,
    [property: JsonPropertyName("qent_sfnr_max12")] decimal? qent_sfnr_max12,
    [property: JsonPropertyName("meses_min_fec_sis")] decimal? meses_min_fec_sis,
    [property: JsonPropertyName("deuda_atraso_sfnr_max12")] decimal? deuda_atraso_sfnr_max12,
    [property: JsonPropertyName("d07qdoc_sum12")] decimal? d07qdoc_sum12,
    [property: JsonPropertyName("grupos_robustos_pobreza")] decimal? grupos_robustos_pobreza,
    [property: JsonPropertyName("sis_des")] string? sis_des,
    [property: JsonPropertyName("ip3")] string? ip3,
    [property: JsonPropertyName("ddtot_con_max12")] decimal? ddtot_con_max12,
    [property: JsonPropertyName("x_gradoinstruccion")] string? x_gradoinstruccion,
    [property: JsonPropertyName("asd_cnt_grdt_years")] decimal? asd_cnt_grdt_years,
    [property: JsonPropertyName("d12iniact_meses")] decimal? d12iniact_meses,
    [property: JsonPropertyName("segmento_riqueza")] string? segmento_riqueza,
    [property: JsonPropertyName("MTOT_NEGATIVO_TOTAL_SFNR")] decimal? MTOT_NEGATIVO_TOTAL_SFNR,
    [property: JsonPropertyName("atr_rcc_avg12")] decimal? atr_rcc_avg12,
    [property: JsonPropertyName("ratio_dtot_rcc_avg09_12")] decimal? ratio_dtot_rcc_avg09_12,
    [property: JsonPropertyName("ratio_dtot_rcc_avg03_12")] decimal? ratio_dtot_rcc_avg03_12,
    [property: JsonPropertyName("ratio_num_empr_sum09_12")] decimal? ratio_num_empr_sum09_12,
    [property: JsonPropertyName("ratio_num_empr_sum03_12")] decimal? ratio_num_empr_sum03_12,
    [property: JsonPropertyName("ratio_d07qdoc_sum09_12")] decimal? ratio_d07qdoc_sum09_12
);
