using MicroserviceSongControllerV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongControllerV5.Data;

/// <summary>
/// Entity Framework Core context for the existing PoliMusic song database.
/// It is the only class that knows how <see cref="Song"/> maps to SQL Server;
/// migrations are not used because the database schema is owned externally.
/// </summary>
public class SongDbContext : DbContext
{
    /// <summary>
    /// Receives options (including the SQL Server connection string) configured in <c>Program.cs</c>.
    /// </summary>
    public SongDbContext(DbContextOptions<SongDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Table set used by the service layer to query and persist songs in <c>dbo.TBL_SONG</c>.
    /// </summary>
    public DbSet<Song> Songs => Set<Song>();

    /// <summary>
    /// Configures the exact mapping to the existing <c>dbo.TBL_SONG</c> table without altering its schema.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Song>(entity =>
        {
            entity.ToTable("TBL_SONG", "dbo");

            entity.HasKey(song => song.IdSong)
                  .HasName("PK_TBL_SONG");

            entity.Property(song => song.IdSong)
                  .HasColumnName("ID_SONG")
                  .HasColumnType("int")
                  .UseIdentityColumn();

            entity.Property(song => song.SongName)
                  .HasColumnName("SONG_NAME")
                  .HasColumnType("varchar(50)")
                  .HasMaxLength(50)
                  .IsUnicode(false)
                  .IsRequired();

            entity.Property(song => song.SongPath)
                  .HasColumnName("SONG_PATH")
                  .HasColumnType("varchar(255)")
                  .HasMaxLength(255)
                  .IsUnicode(false)
                  .IsRequired();

            entity.Property(song => song.Plays)
                  .HasColumnName("PLAYS")
                  .HasColumnType("int");
        });
    }
}
