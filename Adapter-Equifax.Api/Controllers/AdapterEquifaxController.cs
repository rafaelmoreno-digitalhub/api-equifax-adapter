using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Adapter_Equifax.Application.DTOs;
using Adapter_Equifax.Application.Interfaces;

namespace Adapter_Equifax.Api.Controllers;

/// <summary>
/// Controller para operaciones de integración con Equifax.
/// Proporciona endpoints para consultar información crediticia.
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/adapter-equifax")]
[ApiVersion(1.0)]
public sealed class AdapterEquifaxController : ControllerBase
{
    private readonly IEquifaxService _equifaxService;

    /// <summary>
    /// Constructor del controller.
    /// </summary>
    /// <param name="equifaxService">Servicio de lógica de negocio para Equifax.</param>
    public AdapterEquifaxController(IEquifaxService equifaxService)
    {
        _equifaxService = equifaxService;
    }

    /// <summary>
    /// Consulta información crediticia en Equifax.
    /// </summary>
    /// <remarks>
    /// Este endpoint realiza una consulta a la API de Equifax para obtener información crediticia
    /// basada en el documento de identidad proporcionado.
    ///
    /// El proceso incluye:
    /// 1. Validación de los datos de entrada (documento y tipo de documento)
    /// 2. Generación de token OAuth2 (con caché de 24 horas)
    /// 3. Llamada a la API de Equifax
    /// 4. Transformación y retorno de la respuesta
    /// </remarks>
    /// <param name="request">Datos de la consulta: documento y tipo de documento.</param>
    /// <param name="cancellationToken">Token de cancelación para la operación asíncrona.</param>
    /// <returns>Respuesta con la información crediticia consultada o mensaje de error.</returns>
    /// <response code="200">Consulta procesada exitosamente.</response>
    /// <response code="401">No autorizado - token JWT inválido o ausente.</response>
    /// <response code="400">Datos de entrada inválidos.</response>
    /// <response code="500">Error interno del servidor al procesar la consulta.</response>
    [HttpPost("consulta-equifax")]
    public async Task<IActionResult> ConsultarEquifax([FromBody] ConsultaEquifaxRequest request, CancellationToken cancellationToken)
    {
        var response = await _equifaxService.ConsultarAsync(request, cancellationToken);

        return response is null
            ? StatusCode(StatusCodes.Status502BadGateway, new { message = "No se pudo obtener respuesta de Equifax" })
            : Ok(response);
    }
}
