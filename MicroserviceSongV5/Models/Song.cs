using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MicroserviceSongV5.Models;

/// <summary>
/// Entity that represents a row in the existing <c>dbo.TBL_SONG</c> table.
/// Data Annotations keep the C# property names in PascalCase while mapping them
/// explicitly to the legacy SQL column names and validation constraints.
/// </summary>
[Table("TBL_SONG", Schema = "dbo")]
public class Song
{
    /// <summary>
    /// Identity primary key mapped to <c>ID_SONG</c>. SQL Server generates its value on insert.
    /// </summary>
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("ID_SONG")]
    public int IdSong { get; set; }

    /// <summary>
    /// Song title mapped to <c>SONG_NAME VARCHAR(50) NOT NULL</c>.
    /// </summary>
    [Required(ErrorMessage = "Song name is required.")]
    [StringLength(50, ErrorMessage = "Song name cannot exceed 50 characters.")]
    [Column("SONG_NAME", TypeName = "varchar(50)")]
    public string SongName { get; set; } = string.Empty;

    /// <summary>
    /// Song file location mapped to <c>SONG_PATH VARCHAR(255) NOT NULL</c>.
    /// </summary>
    [Required(ErrorMessage = "Song path is required.")]
    [StringLength(255, ErrorMessage = "Song path cannot exceed 255 characters.")]
    [Column("SONG_PATH", TypeName = "varchar(255)")]
    public string SongPath { get; set; } = string.Empty;

    /// <summary>
    /// Optional play counter mapped to <c>PLAYS INT NULL</c>.
    /// </summary>
    [Range(0, int.MaxValue, ErrorMessage = "Plays cannot be negative.")]
    [Column("PLAYS")]
    public int? Plays { get; set; }
}
