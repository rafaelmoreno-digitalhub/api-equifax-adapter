using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Adapter_Equifax.Application.DTOs;
using Adapter_Equifax.Application.Interfaces;

namespace Adapter_Equifax.Api.Controllers;

/// <summary>
/// Endpoint de consulta de información crediticia mediante el servicio de Equifax.
/// </summary>
[ApiController]
[ApiVersion(1.0)]
[Route("api-adapter-equifax/api/v{version:apiVersion}")]
[Produces("application/json", "application/problem+json")]
public sealed class AdapterEquifaxController : ControllerBase
{
    private readonly IEquifaxService _equifaxService;
    private readonly IValidator<ConsultaEquifaxRequest> _validator;

    public AdapterEquifaxController(
        IEquifaxService equifaxService,
        IValidator<ConsultaEquifaxRequest> validator)
    {
        _equifaxService = equifaxService;
        _validator = validator;
    }

    /// <summary>
    /// Consulta información crediticia en Equifax.
    /// </summary>
    /// <param name="documento">Número de documento del titular.</param>
    /// <param name="tipodocumento">Código del tipo de documento.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <response code="200">Consulta procesada exitosamente.</response>
    /// <response code="400">Parámetros de consulta inválidos.</response>
    /// <response code="401">API Key ausente o inválida.</response>
    /// <response code="500">Error interno al procesar la consulta.</response>
    [HttpGet("verificar-informacion-crediticia")]
    [ProducesResponseType(typeof(EquifaxApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> VerificarInformacionCrediticia(
        [FromQuery(Name = "documento")] string? documento,
        [FromQuery(Name = "tipodocumento")] string? tipodocumento,
        CancellationToken cancellationToken)
    {
        var request = new ConsultaEquifaxRequest(
            documento ?? string.Empty,
            tipodocumento ?? string.Empty);

        var validation = await _validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            var detail = string.Join("; ", validation.Errors
                .Select(error => error.ErrorMessage)
                .Distinct());

            return Problem(
                title: "Solicitud inválida",
                detail: detail,
                statusCode: StatusCodes.Status400BadRequest);
        }

        var response = await _equifaxService.ConsultarAsync(request, cancellationToken);

        if (response is null)
        {
            return Problem(
                title: "Error al consultar información crediticia",
                detail: "No fue posible obtener una respuesta del proveedor Equifax.",
                statusCode: StatusCodes.Status500InternalServerError);
        }

        return Ok(response);
    }
}
