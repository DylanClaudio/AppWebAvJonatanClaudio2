using System.ComponentModel.DataAnnotations;

namespace MicroserviceSongControllerV5.Models;

/// <summary>
/// Entity that represents one row of the existing <c>dbo.TBL_SONG</c> table.
/// Data Annotations enforce the input rules, while the Fluent API configuration in
/// <see cref="Data.SongDbContext"/> maps the properties to the SQL Server columns.
/// </summary>
public class Song
{
    /// <summary>
    /// Identity primary key mapped to <c>ID_SONG</c>. SQL Server generates this value on insert.
    /// </summary>
    public int IdSong { get; set; }

    /// <summary>
    /// Song title mapped to <c>SONG_NAME</c> (<c>VARCHAR(50) NOT NULL</c>).
    /// </summary>
    [Required(ErrorMessage = "Song name is required.")]
    [StringLength(50, ErrorMessage = "Song name cannot exceed 50 characters.")]
    public string SongName { get; set; } = string.Empty;

    /// <summary>
    /// Location of the song file mapped to <c>SONG_PATH</c> (<c>VARCHAR(255) NOT NULL</c>).
    /// </summary>
    [Required(ErrorMessage = "Song path is required.")]
    [StringLength(255, ErrorMessage = "Song path cannot exceed 255 characters.")]
    public string SongPath { get; set; } = string.Empty;

    /// <summary>
    /// Optional play counter mapped to <c>PLAYS</c> (<c>INT NULL</c>).
    /// </summary>
    [Range(0, int.MaxValue, ErrorMessage = "Plays cannot be negative.")]
    public int? Plays { get; set; }
}
