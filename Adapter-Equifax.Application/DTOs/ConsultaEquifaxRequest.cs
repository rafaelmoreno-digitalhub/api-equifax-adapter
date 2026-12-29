namespace Adapter_Equifax.Application.DTOs;

public sealed record ConsultaEquifaxRequest(
    string documento,
    string tipodocumento
);
