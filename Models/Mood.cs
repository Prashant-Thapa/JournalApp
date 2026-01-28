using System.ComponentModel.DataAnnotations;

namespace MauiApp1.Models;

/// <summary>
/// Represents a mood that can be associated with journal entries.
/// </summary>
public class Mood
{
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// The name of the mood (e.g., "Happy", "Sad", "Anxious").
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Emoji representation of the mood.
    /// </summary>
    [MaxLength(10)]
    public string Emoji { get; set; } = string.Empty;

    /// <summary>
    /// Color associated with this mood (hex format).
    /// </summary>
    [MaxLength(7)]
    public string Color { get; set; } = "#808080";

    /// <summary>
    /// Whether this is a system-defined mood or user-created.
    /// </summary>
    public bool IsSystemDefined { get; set; } = true;

    /// <summary>
    /// Display order for sorting moods.
    /// </summary>
    public int DisplayOrder { get; set; }
}
