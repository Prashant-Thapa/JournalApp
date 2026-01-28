using System.ComponentModel.DataAnnotations;

namespace MauiApp1.Models;

/// <summary>
/// Represents a tag that can be used to classify journal entries.
/// </summary>
public class Tag
{
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// The name of the tag.
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Color associated with this tag (hex format).
    /// </summary>
    [MaxLength(7)]
    public string Color { get; set; } = "#6c757d";

    /// <summary>
    /// Whether this is a pre-built tag or user-created.
    /// </summary>
    public bool IsPrebuilt { get; set; } = false;

    /// <summary>
    /// Entries associated with this tag.
    /// </summary>
    public ICollection<JournalEntryTag> JournalEntryTags { get; set; } = new List<JournalEntryTag>();
}
