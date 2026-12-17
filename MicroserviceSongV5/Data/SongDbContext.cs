using MicroserviceSongV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongV5.Data;

/// <summary>
/// EF Core context for the PoliMusic song database.
/// It exposes <c>TBL_SONG</c> through <see cref="Songs"/> and is resolved from
/// the built-in dependency injection container in each endpoint handler.
/// </summary>
public class SongDbContext : DbContext
{
    public SongDbContext(DbContextOptions<SongDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Read/write set of songs stored in <c>dbo.TBL_SONG</c>.
    /// </summary>
    public DbSet<Song> Songs => Set<Song>();

    /// <summary>
    /// Configures the exact mapping to the existing SQL Server table.
    /// The schema is owned by the database, so this project does not use migrations
    /// or attempt to create or alter <c>TBL_SONG</c>.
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
                  .ValueGeneratedOnAdd();

            entity.Property(song => song.SongName)
                  .HasColumnName("SONG_NAME")
                  .HasColumnType("varchar(50)")
                  .HasMaxLength(50)
                  .IsRequired();

            entity.Property(song => song.SongPath)
                  .HasColumnName("SONG_PATH")
                  .HasColumnType("varchar(255)")
                  .HasMaxLength(255)
                  .IsRequired();

            entity.Property(song => song.Plays)
                  .HasColumnName("PLAYS")
                  .HasColumnType("int");
        });
    }
}
