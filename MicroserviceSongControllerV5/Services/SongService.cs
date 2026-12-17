using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Interfaces;
using MicroserviceSongControllerV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongControllerV5.Services;

/// <summary>
/// Concrete implementation of <see cref="ISongService"/>.
/// It owns all business rules and EF Core data access so the controller never queries the database directly.
/// </summary>
public class SongService : ISongService
{
    private readonly SongDbContext _context;

    /// <summary>
    /// Constructor dependency injection: ASP.NET Core supplies the scoped
    /// <see cref="SongDbContext"/> registered in <c>Program.cs</c>.
    /// </summary>
    public SongService(SongDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Song>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        // Read-only query: AsNoTracking avoids change-tracking overhead for returned entities.
        return await _context.Songs
            .AsNoTracking()
            .OrderBy(song => song.IdSong)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Song?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        // Read-only query: the entity is not going to be modified in this request.
        return await _context.Songs
            .AsNoTracking()
            .FirstOrDefaultAsync(song => song.IdSong == id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Song> CreateAsync(Song song, CancellationToken cancellationToken = default)
    {
        // Copy only editable fields into a new entity. This guarantees ID_SONG is generated
        // by SQL Server and ignores any idSong sent by the client.
        var newSong = new Song
        {
            SongName = song.SongName.Trim(),
            SongPath = song.SongPath.Trim(),
            Plays = song.Plays
        };

        _context.Songs.Add(newSong);
        await _context.SaveChangesAsync(cancellationToken);

        // After SaveChangesAsync, EF Core fills newSong.IdSong with the generated identity value.
        return newSong;
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(int id, Song song, CancellationToken cancellationToken = default)
    {
        var existingSong = await FindTrackedByIdAsync(id, cancellationToken);

        if (existingSong is null)
        {
            return false;
        }

        // Only the editable columns are copied; the route ID and existing identity are preserved.
        existingSong.SongName = song.SongName.Trim();
        existingSong.SongPath = song.SongPath.Trim();
        existingSong.Plays = song.Plays;

        return await SaveExistingRowChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var existingSong = await FindTrackedByIdAsync(id, cancellationToken);

        if (existingSong is null)
        {
            return false;
        }

        _context.Songs.Remove(existingSong);

        return await SaveExistingRowChangesAsync(cancellationToken);
    }

    // Shared lookup for update and delete. It tracks the entity because both operations change the row.
    private Task<Song?> FindTrackedByIdAsync(int id, CancellationToken cancellationToken)
    {
        return _context.Songs.FirstOrDefaultAsync(song => song.IdSong == id, cancellationToken);
    }

    // Shared save for update and delete. If another request removed the row after our lookup,
    // EF Core reports zero affected rows as a concurrency exception, which callers treat as 404.
    private async Task<bool> SaveExistingRowChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }
    }
}
