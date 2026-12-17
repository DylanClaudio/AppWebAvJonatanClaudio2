using MicroserviceSongV5.Data;
using MicroserviceSongV5.Models;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Read the SQL Server connection string from appsettings.json (ConnectionStrings:SongDatabase).
// In other environments it can be overridden with appsettings.{Environment}.json, user-secrets, or environment variables.
var connectionString = builder.Configuration.GetConnectionString("SongDatabase")
    ?? throw new InvalidOperationException("Connection string 'SongDatabase' is not configured.");

// Dependency injection: SongDbContext is scoped per request and configured to use the SQL Server provider.
builder.Services.AddDbContext<SongDbContext>(options => options.UseSqlServer(connectionString));

// Swagger/OpenAPI: AddEndpointsApiExplorer discovers Minimal API route handlers for the OpenAPI document.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MicroserviceSongV5 API",
        Version = "v1",
        Description = "Minimal Web API for CRUD operations on the TBL_SONG table in SQL Server."
    });
});

var app = builder.Build();

// Global exception handling: log the full error on the server, but return only generic ProblemDetails
// responses so connection strings, SQL errors, and stack traces are never exposed to API clients.
// BadHttpRequestException represents client errors (missing/malformed body, unsupported media type),
// so its 4xx status code is preserved instead of being turned into a 500.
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

// Swagger UI is enabled only in Development. The JSON document is served by UseSwagger.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "MicroserviceSongV5 API v1");
        options.DocumentTitle = "MicroserviceSongV5 API - Swagger UI";
        options.RoutePrefix = "swagger"; // Swagger UI: /swagger | OpenAPI JSON: /swagger/v1/swagger.json
    });
}

// Group all song routes under /api/songs and tag them together in Swagger.
var songs = app.MapGroup("/api/songs")
    .WithTags("Songs");

// GET /api/songs
// Returns every row from TBL_SONG. AsNoTracking avoids change-tracking overhead for read-only data.
songs.MapGet("", async (SongDbContext db, CancellationToken cancellationToken) =>
    {
        var allSongs = await db.Songs
            .AsNoTracking()
            .OrderBy(song => song.IdSong)
            .ToListAsync(cancellationToken);

        return Results.Ok(allSongs);
    })
    .WithName("GetSongs")
    .WithSummary("Retrieve all songs")
    .WithDescription("Returns all records from TBL_SONG ordered by ID_SONG.")
    .Produces<List<Song>>(StatusCodes.Status200OK)
    .ProducesProblem(StatusCodes.Status500InternalServerError);

// GET /api/songs/{id}
// Returns a single song by its identity value, or 404 when no row matches the supplied ID.
songs.MapGet("/{id:int}", async (int id, SongDbContext db, CancellationToken cancellationToken) =>
    {
        var song = await db.Songs
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.IdSong == id, cancellationToken);

        return song is null
            ? Results.NotFound()
            : Results.Ok(song);
    })
    .WithName("GetSongById")
    .WithSummary("Retrieve a song by ID")
    .WithDescription("Returns the song whose ID_SONG matches the route value, or 404 Not Found if it does not exist.")
    .Produces<Song>(StatusCodes.Status200OK)
    .Produces(StatusCodes.Status404NotFound)
    .ProducesProblem(StatusCodes.Status500InternalServerError);

// POST /api/songs
// Validates and inserts a new song. ID_SONG is generated by SQL Server; any idSong sent by the client is ignored.
songs.MapPost("", async (Song song, SongDbContext db, CancellationToken cancellationToken) =>
    {
        NormalizeSong(song);

        var validationErrors = ValidateSong(song);
        if (validationErrors.Count > 0)
        {
            return Results.ValidationProblem(validationErrors);
        }

        var newSong = new Song
        {
            SongName = song.SongName,
            SongPath = song.SongPath,
            Plays = song.Plays
        };

        db.Songs.Add(newSong);
        await db.SaveChangesAsync(cancellationToken);

        // 201 Created with a Location header pointing to GET /api/songs/{id} and the saved entity in the body.
        return Results.Created($"/api/songs/{newSong.IdSong}", newSong);
    })
    .WithName("CreateSong")
    .WithSummary("Create a new song")
    .WithDescription("Inserts a new record into TBL_SONG and returns the created song with the identity ID generated by SQL Server. The idSong field in the request body is ignored.")
    .Accepts<Song>("application/json")
    .Produces<Song>(StatusCodes.Status201Created)
    .ProducesValidationProblem()
    .ProducesProblem(StatusCodes.Status500InternalServerError);

// PUT /api/songs/{id}
// Verifies that the song exists, validates the body, updates the tracked entity, and returns 204 No Content.
songs.MapPut("/{id:int}", async (int id, Song song, SongDbContext db, CancellationToken cancellationToken) =>
    {
        var existingSong = await db.Songs
            .FirstOrDefaultAsync(item => item.IdSong == id, cancellationToken);

        if (existingSong is null)
        {
            return Results.NotFound();
        }

        NormalizeSong(song);

        var validationErrors = ValidateSong(song);
        if (validationErrors.Count > 0)
        {
            return Results.ValidationProblem(validationErrors);
        }

        existingSong.SongName = song.SongName;
        existingSong.SongPath = song.SongPath;
        existingSong.Plays = song.Plays;

        await db.SaveChangesAsync(cancellationToken);

        return Results.NoContent();
    })
    .WithName("UpdateSong")
    .WithSummary("Update an existing song")
    .WithDescription("Updates the song identified by the route ID. The route ID is authoritative and idSong in the request body is ignored.")
    .Accepts<Song>("application/json")
    .Produces(StatusCodes.Status204NoContent)
    .ProducesValidationProblem()
    .Produces(StatusCodes.Status404NotFound)
    .ProducesProblem(StatusCodes.Status500InternalServerError);

// DELETE /api/songs/{id}
// Verifies that the song exists, deletes it, and returns 204 No Content. Missing IDs return 404 Not Found.
songs.MapDelete("/{id:int}", async (int id, SongDbContext db, CancellationToken cancellationToken) =>
    {
        var song = await db.Songs
            .FirstOrDefaultAsync(item => item.IdSong == id, cancellationToken);

        if (song is null)
        {
            return Results.NotFound();
        }

        db.Songs.Remove(song);
        await db.SaveChangesAsync(cancellationToken);

        return Results.NoContent();
    })
    .WithName("DeleteSong")
    .WithSummary("Delete a song")
    .WithDescription("Deletes the song identified by the route ID, or returns 404 Not Found if it does not exist.")
    .Produces(StatusCodes.Status204NoContent)
    .Produces(StatusCodes.Status404NotFound)
    .ProducesProblem(StatusCodes.Status500InternalServerError);

app.Run();

// Trims user-provided text so leading/trailing whitespace is not stored and blank values are rejected consistently.
static void NormalizeSong(Song song)
{
    song.SongName = song.SongName?.Trim() ?? string.Empty;
    song.SongPath = song.SongPath?.Trim() ?? string.Empty;
}

// Validates the request body against the database constraints before EF Core sends any SQL to SQL Server.
// Error keys use camelCase to match the JSON request property names.
static Dictionary<string, string[]> ValidateSong(Song song)
{
    var errors = new Dictionary<string, string[]>();

    if (string.IsNullOrWhiteSpace(song.SongName))
    {
        errors["songName"] = ["Song name is required."];
    }
    else if (song.SongName.Length > 50)
    {
        errors["songName"] = ["Song name cannot exceed 50 characters."];
    }

    if (string.IsNullOrWhiteSpace(song.SongPath))
    {
        errors["songPath"] = ["Song path is required."];
    }
    else if (song.SongPath.Length > 255)
    {
        errors["songPath"] = ["Song path cannot exceed 255 characters."];
    }

    if (song.Plays is < 0)
    {
        errors["plays"] = ["Plays cannot be negative."];
    }

    return errors;
}
