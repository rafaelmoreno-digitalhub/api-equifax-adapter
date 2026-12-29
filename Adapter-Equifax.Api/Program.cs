using System.Text;
using System.Text.Json.Nodes;
using Microsoft.OpenApi;
using Asp.Versioning;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Enrichers.OpenTelemetry;
using Serilog.Sinks.RabbitMQ;
using Adapter_Equifax.Api.Extensions;
using Adapter_Equifax.Api.Filters;
using Adapter_Equifax.Api.Logging;
using Adapter_Equifax.Api.Middleware;
using Adapter_Equifax.Application;
using Adapter_Equifax.Infrastructure;
using Adapter_Equifax.Infrastructure.Middleware;

// ── Serilog: logger mínimo de arranque (antes de leer appsettings) ────────────
Serilog.Debugging.SelfLog.Enable(Console.Error);
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console(new Adapter_EquifaxJsonFormatter())
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // ── Serilog — configuración completa con formato estructurado estándar ────
    // Produce JSON con el shape: timestamp, level, service, version, environment,
    // traceId, spanId, correlationId, userId, message, exception, context{}, http{}.
    builder.Host.UseSerilog((ctx, services, cfg) =>
    {
        var formatter   = new Adapter_EquifaxJsonFormatter();
        var environment = ctx.HostingEnvironment.EnvironmentName.ToLowerInvariant();
        var serviceNameRaw = ctx.Configuration["OpenTelemetry:ServiceName"];
        var serviceName = string.IsNullOrWhiteSpace(serviceNameRaw) ? "Adapter_Equifax" : serviceNameRaw;
        var version     = ctx.Configuration["App:Version"] ?? "1.0.0";

        cfg.ReadFrom.Configuration(ctx.Configuration)
           .ReadFrom.Services(services)
           // ── Propiedades fijas del servicio ────────────────────────────────
           .Enrich.FromLogContext()
           .Enrich.WithProperty("ServiceName",    serviceName)
           .Enrich.WithProperty("ServiceVersion", version)
           .Enrich.WithProperty("EnvironmentName", environment)
           // ── TraceId y SpanId del Activity de OpenTelemetry activo ─────────
           .Enrich.WithOpenTelemetryTraceId()
           .Enrich.WithOpenTelemetrySpanId()
           // ── Sinks ─────────────────────────────────────────────────────────
           .WriteTo.Console(formatter)
           .WriteTo.File(
               formatter: formatter,
               path: "logs/adapter_equifax-.log",
               rollingInterval: RollingInterval.Day,
               retainedFileCountLimit: 7);

        var rabbitHost = ctx.Configuration["RabbitMQ:Host"];
        if (!string.IsNullOrWhiteSpace(rabbitHost))
        {
            var clientConfig = new RabbitMQClientConfiguration
            {
                Hostnames    = { rabbitHost },
                Port         = int.TryParse(ctx.Configuration["RabbitMQ:Port"], out var p) ? p : 5672,
                Username     = ctx.Configuration["RabbitMQ:Username"] ?? "guest",
                Password     = ctx.Configuration["RabbitMQ:Password"] ?? "guest",
                Exchange     = ctx.Configuration["RabbitMQ:LogsExchange"] ?? "logs_exchange",
                ExchangeType = "fanout",
                DeliveryMode = RabbitMQDeliveryMode.Durable
            };
            var sinkConfig = new RabbitMQSinkConfiguration { TextFormatter = formatter };
            cfg.WriteTo.RabbitMQ(clientConfig, sinkConfig);
        }
    });

    // ── Controladores + JSON ──────────────────────────────────────────────────
    builder.Services.AddControllers(options =>
        {
            options.Filters.Add<ValidationFilter>();
        })
        .AddJsonOptions(options =>
            options.JsonSerializerOptions.Converters.Add(
                new System.Text.Json.Serialization.JsonStringEnumConverter()));

    // ── OpenAPI (nativo .NET 10) ──────────────────────────────────────────────
    builder.Services.AddOpenApi(options =>
    {
        // Metadatos generales del contrato OpenAPI.
        options.AddDocumentTransformer((document, context, ct) =>
        {
            document.Info.Version = "1.0.0";
            document.Info.Description =
                "API adaptadora que consulta información crediticia en Equifax y entrega el resultado normalizado al sistema consumidor.";
            return Task.CompletedTask;
        });

        // Workaround .NET 10 y metadatos específicos del endpoint de consulta.
        // No se modifica ninguna operación de autenticación/login.
        options.AddOperationTransformer((operation, context, ct) =>
        {
            if (operation.Parameters != null)
            {
                for (int i = operation.Parameters.Count - 1; i >= 0; i--)
                {
                    if (operation.Parameters[i].Schema == null)
                        operation.Parameters.RemoveAt(i);
                }
            }

            var relativePath = context.Description.RelativePath?.TrimStart('/');
            var isCreditQuery =
                string.Equals(context.Description.HttpMethod, "GET", StringComparison.OrdinalIgnoreCase) &&
                string.Equals(relativePath, "api-adapter-equifax/api/v1/verificar-informacion-crediticia", StringComparison.OrdinalIgnoreCase);

            if (!isCreditQuery)
                return Task.CompletedTask;

            operation.Description =
                "Consulta en Equifax la información crediticia del titular a partir del número y tipo de documento. Devuelve los datos personales, atributos de evaluación y, cuando corresponda, los códigos de error informados por el proveedor.";

            const string successExample = """
            {
              "transactionId": "00000000-0000-0000-0000-000000000000",
              "status": "completed",
              "interconnectResponse": {
                "personalInformation": {
                  "documento": "00000000",
                  "tipoDocumento": "1",
                  "nombres": "NOMBRE DE EJEMPLO"
                },
                "atributos": {
                  "scoreTelco": 493,
                  "scoreFinal": 338,
                  "ratioDdtcConDtotRccAvg12": 0,
                  "dtotNegMax12": 40160.1,
                  "gasedu": null,
                  "gasbeb": null,
                  "hog": null,
                  "pred": null,
                  "dtotNegMax03": 17685.27,
                  "qentSfnrSum12": 0,
                  "nEdad": 38,
                  "qentSfnrMax12": 0,
                  "mesesMinFecSis": null,
                  "deudaAtrasoSfnrMax12": null,
                  "d07qdocSum12": null,
                  "gruposRobustosPobreza": null,
                  "sisDes": null,
                  "ip3": null,
                  "ddtotConMax12": null,
                  "xGradoinstruccion": null,
                  "asdCntGrdtYears": null,
                  "d12iniactMeses": null,
                  "segmentoRiqueza": null,
                  "mTOTNEGATIVOTOTALSFNR": null,
                  "atrRccAvg12": null,
                  "ratioDtotRccAvg0912": null,
                  "ratioDtotRccAvg0312": null,
                  "ratioNumEmprSum0912": null,
                  "ratioNumEmprSum0312": null,
                  "ratioD07qdocSum0912": null
                },
                "codigoError": null,
                "mensajeError": null
              },
              "originalTransactionId": null
            }
            """;

            if (operation.Responses.TryGetValue("200", out var successResponse) &&
                successResponse is OpenApiResponse concreteSuccessResponse &&
                concreteSuccessResponse.Content.TryGetValue("application/json", out var successContent) &&
                successContent is OpenApiMediaType concreteSuccessContent)
            {
                concreteSuccessContent.Example = JsonNode.Parse(successExample);
            }

            if (operation.Responses.TryGetValue("400", out var badRequest) &&
                badRequest is OpenApiResponse concreteBadRequest)
            {
                var example = JsonNode.Parse("""
                {
                  "type": "about:blank",
                  "title": "Solicitud inválida",
                  "status": 400,
                  "detail": "Los parámetros de consulta no cumplen las validaciones requeridas."
                }
                """);
                foreach (var mediaType in concreteBadRequest.Content.Values)
                {
                    if (mediaType is OpenApiMediaType concreteMediaType)
                        concreteMediaType.Example = example?.DeepClone();
                }
            }

            if (operation.Responses.TryGetValue("401", out var unauthorized) &&
                unauthorized is OpenApiResponse concreteUnauthorized)
            {
                var example = JsonNode.Parse("""
                {
                  "type": "about:blank",
                  "title": "No autorizado",
                  "status": 401,
                  "detail": "La API Key está ausente o no es válida."
                }
                """);
                foreach (var mediaType in concreteUnauthorized.Content.Values)
                {
                    if (mediaType is OpenApiMediaType concreteMediaType)
                        concreteMediaType.Example = example?.DeepClone();
                }
            }

            if (operation.Responses.TryGetValue("500", out var serverError) &&
                serverError is OpenApiResponse concreteServerError)
            {
                var example = JsonNode.Parse("""
                {
                  "type": "about:blank",
                  "title": "Error interno",
                  "status": 500,
                  "detail": "Ocurrió un error al procesar la consulta de información crediticia."
                }
                """);
                foreach (var mediaType in concreteServerError.Content.Values)
                {
                    if (mediaType is OpenApiMediaType concreteMediaType)
                        concreteMediaType.Example = example?.DeepClone();
                }
            }

            return Task.CompletedTask;
        });
    });

    // Los comentarios XML (/// <summary>) se generan con GenerateDocumentationFile
    // y Microsoft.AspNetCore.OpenApi los incluye automáticamente en el documento.
    builder.Services.AddEndpointsApiExplorer();

    // ── OpenTelemetry — trazas distribuidas ──────────────────────────────────
    // Canal de alta performance: API → OTLP/gRPC → Jaeger → OpenSearch + Jaeger UI :16686.
    // El exporter OTLP se activa solo cuando "OpenTelemetry:OtlpEndpoint" está configurado.
    var serviceNameRaw = builder.Configuration["OpenTelemetry:ServiceName"];
    var serviceName    = string.IsNullOrWhiteSpace(serviceNameRaw) ? "Adapter_Equifax" : serviceNameRaw;
    var otlpEndpoint = builder.Configuration["OpenTelemetry:OtlpEndpoint"];
    var version      = builder.Configuration["App:Version"] ?? "1.0.0";

    builder.Services.AddOpenTelemetry()
        .ConfigureResource(resource => resource.AddService(
            serviceName: serviceName,
            serviceVersion: version,
            serviceInstanceId: Environment.MachineName))
        .WithTracing(tracing =>
        {
            tracing.AddAspNetCoreInstrumentation()
                   .AddHttpClientInstrumentation();

            if (!string.IsNullOrWhiteSpace(otlpEndpoint))
                tracing.AddOtlpExporter(opts => opts.Endpoint = new Uri(otlpEndpoint));
        });

    // ── Application + Infrastructure (DI centralizada por capa) ──────────────
    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);

    // ── API Versioning — versión configurable desde appsettings ──────────────
    // Los controllers usan [ApiVersion(1.0)] y ruta "api/v{version:apiVersion}/...".
    // La versión por defecto se lee de ApiVersioning:DefaultMajorVersion y
    // ApiVersioning:DefaultMinorVersion.
    var apiVersionConfig = builder.Configuration.GetSection("ApiVersioning");
    var defaultMajor      = int.TryParse(apiVersionConfig["DefaultMajorVersion"], out var maj) ? maj : 1;
    var defaultMinor      = int.TryParse(apiVersionConfig["DefaultMinorVersion"], out var min) ? min : 0;

    builder.Services.AddApiVersioning(options =>
    {
        options.DefaultApiVersion              = new ApiVersion(defaultMajor, defaultMinor);
        options.AssumeDefaultVersionWhenUnspecified = true;
        options.ReportApiVersions              = true;
        options.ApiVersionReader               = new UrlSegmentApiVersionReader();
    })
    .AddMvc()
    .AddApiExplorer(options =>
    {
        options.GroupNameFormat           = "'v'VVV";
        options.SubstituteApiVersionInUrl = true;
    })
    // Aplicar la versión semántica al documento generado por Asp.Versioning.
    // Este registro es el que crea los documentos por grupo (v1, v2, ...).
    .AddOpenApi(options =>
    {
        options.Document.AddDocumentTransformer((document, context, ct) =>
        {
            document.Info.Version = "1.0.0";
            return Task.CompletedTask;
        });
    });

    // ── Auth JWT (OPCIONAL) ──────────────────────────────────────────────────
    // Si "JwtSettings:Secret" está vacío, la app arranca igual: /health y endpoints
    // públicos funcionan, pero /login no puede generar tokens y los endpoints [Authorize]
    // rechazan requests. Configura el Secret para habilitar la autenticación.
    var jwtSettings = builder.Configuration.GetSection("JwtSettings");
    var secret      = jwtSettings["Secret"];

    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            if (string.IsNullOrWhiteSpace(secret))
                return;

            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer           = true,
                ValidateAudience         = true,
                ValidateLifetime         = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer              = jwtSettings["Issuer"],
                ValidAudience            = jwtSettings["Audience"],
                IssuerSigningKey         = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret))
            };
        });

    builder.Services.AddAuthorization();

    // ─────────────────────────────────────────────────────────────────────────
    var app = builder.Build();

    // ── OpenAPI + Scalar UI ───────────────────────────────────────────────────
    // UI disponible en: http://localhost:5000/scalar/v1
    // Flujo de autenticación en Scalar:
    //   1. Llama POST /api/auth/login desde Scalar y copia el accessToken.
    //   2. Haz clic en el ícono 🔒 (esquina superior derecha) y pega el token.
    //   3. Scalar agrega "Authorization: Bearer <token>" en todos los requests.
    // Un documento OpenAPI por versión de API (v1, v2, ...)
    app.MapOpenApi().WithDocumentPerVersion();

    var apiDescriptions = app.DescribeApiVersions();
    app.MapScalarApiReference(options =>
    {
        options.WithTitle(serviceName)
               .AddPreferredSecuritySchemes("BearerAuth")
               .AddHttpAuthentication("BearerAuth", auth => { auth.Token = ""; });

        for (var i = 0; i < apiDescriptions.Count; i++)
        {
            var description = apiDescriptions[i];
            options.AddDocument(description.GroupName, description.GroupName);
        }
    });

    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/error");
        app.UseHsts();
    }

    app.UseHttpsRedirection();

    // ── Middleware de seguridad HTTP (headers) ────────────────────────────────
    app.UseMiddleware<SecurityHeadersMiddleware>();

    // ── Manejo global de excepciones (respuesta JSON estructurada) ───────────
    app.UseMiddleware<GlobalExceptionMiddleware>();

    // ── API Key (OPT-IN: solo valida si "Security:ApiKey" está configurada) ──
    app.UseMiddleware<ApiKeyMiddleware>();

    // ── Log Enrichment: CorrelationId + UserId en cada request ───────────────
    app.UseMiddleware<LogEnrichmentMiddleware>();

    // ── Serilog Request Logging con campos http{} estructurados ──────────────
    // Inyecta Http.method, Http.path, Http.statusCode y Http.durationMs
    // como propiedades Serilog que Adapter_EquifaxJsonFormatter agrupa en http{}.
    app.UseSerilogRequestLogging(options =>
    {
        options.EnrichDiagnosticContext = (diag, http) =>
        {
            diag.Set("Http.method", http.Request.Method);
            diag.Set("Http.path",   http.Request.Path.Value);
        };
        options.MessageTemplate = "HTTP {Http.method} {Http.path} → {StatusCode} en {Elapsed:0}ms";
    });

    app.UseAuthentication();
    app.UseAuthorization();

    // ── Health Check — GET /health (público, sin auth) ────────────────────────
    app.MapHealthCheckEndpoints();

    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "La aplicación terminó inesperadamente");
}
finally
{
    Log.CloseAndFlush();
}
