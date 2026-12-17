using System.Reflection;
using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Interfaces;
using MicroserviceSongControllerV5.Services;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Read the SQL Server connection string from appsettings.json (ConnectionStrings:SongDatabase).
// It can be overridden per environment through appsettings.{Environment}.json, user-secrets, or environment variables.
var connectionString = builder.Configuration.GetConnectionString("SongDatabase")
    ?? throw new InvalidOperationException("Connection string 'SongDatabase' is not configured.");

// Dependency injection: SongDbContext is scoped (one instance per HTTP request) and uses SQL Server.
builder.Services.AddDbContext<SongDbContext>(options => options.UseSqlServer(connectionString));

// Dependency injection: whenever a controller asks for ISongService, DI creates a SongService
// for the same request and injects that request's SongDbContext into its constructor.
builder.Services.AddScoped<ISongService, SongService>();

// Register MVC controllers; [ApiController] enables automatic model validation and ProblemDetails responses.
builder.Services.AddControllers();
builder.Services.AddProblemDetails();

// Swagger/OpenAPI: AddEndpointsApiExplorer discovers the controller actions and their metadata.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MicroserviceSongControllerV5 API",
        Version = "v1",
        Description = "Controller-based ASP.NET Core Web API for CRUD operations on the existing dbo.TBL_SONG table in SQL Server."
    });

    // Include the XML comments generated at build time so Swagger shows summaries,
    // parameter descriptions, and response codes documented on SongController.
    var xmlFileName = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlFilePath = Path.Combine(AppContext.BaseDirectory, xmlFileName);
    if (File.Exists(xmlFilePath))
    {
        options.IncludeXmlComments(xmlFilePath);
    }
});

var app = builder.Build();

// Global exception handling: log full details on the server, but return only generic ProblemDetails
// to clients so SQL errors, stack traces, connection strings, and credentials are never exposed.
// BadHttpRequestException represents client errors, so its 4xx status code is preserved.
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();

        var statusCode = exception is BadHttpRequestException badHttpRequestException
            ? badHttpRequestException.StatusCode
            : StatusCodes.Status500InternalServerError;

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError(
                exception,
                "Unhandled exception while processing {HttpMethod} {RequestPath}.",
                context.Request.Method,
                context.Request.Path);
        }
        else
        {
            logger.LogWarning(
                exception,
                "Rejected request while processing {HttpMethod} {RequestPath} with status code {StatusCode}.",
                context.Request.Method,
                context.Request.Path,
                statusCode);
        }

        context.Response.StatusCode = statusCode;

        var problem = statusCode switch
        {
            StatusCodes.Status400BadRequest => Results.Problem(
                statusCode: statusCode,
                title: "Invalid request.",
                detail: "The request body is missing, malformed, or does not match the expected JSON format."),
            StatusCodes.Status413PayloadTooLarge => Results.Problem(
                statusCode: statusCode,
                title: "Payload too large.",
                detail: "The request body exceeds the allowed size."),
            StatusCodes.Status415UnsupportedMediaType => Results.Problem(
                statusCode: statusCode,
                title: "Unsupported media type.",
                detail: "Send the request body with Content-Type application/json."),
            _ => Results.Problem(
                statusCode: statusCode,
                title: "An unexpected error occurred.",
                detail: "The server could not process the request. Please try again later.")
        };

        await problem.ExecuteAsync(context);
    });
});

// Swagger UI is enabled only in Development. The OpenAPI JSON is served at /swagger/v1/swagger.json.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "MicroserviceSongControllerV5 API v1");
        options.DocumentTitle = "MicroserviceSongControllerV5 API - Swagger UI";
        options.RoutePrefix = "swagger"; // Swagger UI: /swagger
    });
}

// Map attribute-routed controllers (SongController: /api/song).
app.MapControllers();

app.Run();
