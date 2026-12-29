using System.Text.Json.Serialization;

namespace Adapter_Equifax.Application.DTOs;

public sealed record EquifaxApiRequest(
    [property: JsonPropertyName("applicants")] Applicants Applicants,
    [property: JsonPropertyName("productData")] ProductData ProductData
);

public sealed record Applicants(
    [property: JsonPropertyName("primaryConsumer")] PrimaryConsumer PrimaryConsumer
);

public sealed record PrimaryConsumer(
    [property: JsonPropertyName("personalInformation")] PersonalInformation PersonalInformation
);

public sealed record PersonalInformation(
    [property: JsonPropertyName("documento")] string documento,
    [property: JsonPropertyName("tipoDocumento")] string tipoDocumento
);

public sealed record ProductData(
    [property: JsonPropertyName("configuration")] string configuration,
    [property: JsonPropertyName("customer")] string customer,
    [property: JsonPropertyName("model")] string model,
    [property: JsonPropertyName("billTo")] string billTo,
    [property: JsonPropertyName("shipTo")] string shipTo
);
