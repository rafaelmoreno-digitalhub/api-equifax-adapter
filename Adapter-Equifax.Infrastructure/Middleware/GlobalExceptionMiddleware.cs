using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using MySqlConnector;

namespace Adapter_Equifax.Infrastructure.Middleware;

/// <summary>
/// Middleware global de excepciones. Para el endpoint de consulta Equifax responde
/// con Problem Details; los demás endpoints conservan su formato anterior.
/// </summary>
public sealed class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error no manejado en {Method} {Path}",
                context.Request.Method, context.Request.Path);

            var (statusCode, code, message) = ClasificarExcepcion(ex);

            if (EsEndpointConsultaEquifax(context))
            {
                var problemStatus = statusCode is StatusCodes.Status400BadRequest or StatusCodes.Status401Unauthorized
                    ? statusCode
                    : StatusCodes.Status500InternalServerError;

                var (title, detail) = problemStatus switch
                {
                    StatusCodes.Status400BadRequest => ("Solicitud inválida", message),
                    StatusCodes.Status401Unauthorized => ("No autorizado", "La solicitud no cuenta con autorización válida."),
                    _ => ("Error interno del servidor", "Ocurrió un error interno al consultar la información crediticia.")
                };

                context.Response.Clear();
                context.Response.StatusCode = problemStatus;
                await context.Response.WriteAsJsonAsync(
                    new { title, status = problemStatus, detail },
                    contentType: "application/problem+json",
                    cancellationToken: context.RequestAborted);
                return;
            }

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            await context.Response.WriteAsJsonAsync(new
            {
                ok = false,
                error = new
                {
                    code,
                    http_status = statusCode,
                    message,
                    sistema_origen = ObtenerSistemaOrigen(ex)
                },
                traceId = context.TraceIdentifier
            });
        }
    }

    private static bool EsEndpointConsultaEquifax(HttpContext context)
        => context.Request.Path.Value?.EndsWith(
            "/api/v1/verificar-informacion-crediticia",
            StringComparison.OrdinalIgnoreCase) == true
           || context.Request.Path.Value?.EndsWith(
            "/api/v1.0/verificar-informacion-crediticia",
            StringComparison.OrdinalIgnoreCase) == true;

    private static Exception Unwrap(Exception ex)
        => ex is AggregateException agg
            ? agg.InnerExceptions.FirstOrDefault() ?? ex
            : ex;

    private static (int StatusCode, string Code, string Message) ClasificarExcepcion(Exception ex)
    {
        var inner = Unwrap(ex);

        return inner switch
        {
            MySqlException { Number: 0 } mySql
                when mySql.Message.Contains("Timeout", StringComparison.OrdinalIgnoreCase) =>
                (503, "BD_TIMEOUT", "La base de datos MySQL no respondió en el tiempo esperado."),

            MySqlException =>
                (503, "BD_NO_DISPONIBLE", "No se pudo conectar a la base de datos MySQL."),

            _ when EsSqlException(inner) =>
                (503, "BD_NO_DISPONIBLE", "No se pudo conectar a la base de datos SQL Server."),

            TaskCanceledException or OperationCanceledException =>
                (504, "TIMEOUT", "La operación fue cancelada por timeout."),

            KeyNotFoundException =>
                (404, "NO_ENCONTRADO", "Recurso no encontrado."),

            UnauthorizedAccessException =>
                (401, "SIN_AUTORIZACION", "Sin autorización."),

            ArgumentException =>
                (400, "ARGUMENTO_INVALIDO", inner.Message),

            _ =>
                (500, "INTERNAL_ERROR", "Error interno del servidor.")
        };
    }

    private static string ObtenerSistemaOrigen(Exception ex)
    {
        var inner = Unwrap(ex);

        return inner switch
        {
            MySqlException => "MySQL",
            _ when EsSqlException(inner) => "SQL Server",
            _ => "Backend"
        };
    }

    private static bool EsSqlException(Exception ex)
        => ex.GetType().FullName == "Microsoft.Data.SqlClient.SqlException";
}
