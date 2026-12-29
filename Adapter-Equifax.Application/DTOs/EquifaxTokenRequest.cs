using System.Text.Json.Serialization;

namespace Adapter_Equifax.Application.DTOs;

public sealed record EquifaxTokenRequest(
    [property: JsonPropertyName("grant_type")] string GrantType,
    [property: JsonPropertyName("scope")] string Scope
);
