using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MauiApp1.Models;

/// <summary>
/// Represents a single journal entry. Only one entry is allowed per day.
/// </summary>
public class JournalEntry
{
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// The title of the journal entry.
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// The content of the journal entry in Markdown format.
    /// </summary>
    [Required]
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// The date of the journal entry (only date part, no time).
    /// Ensures only one entry per day.
    /// </summary>
    [Required]
    public DateTime EntryDate { get; set; }

    /// <summary>
    /// System timestamp when the entry was created.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// System timestamp when the entry was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Word count of the entry content.
    /// </summary>
    public int WordCount { get; set; }

    /// <summary>
    /// The primary mood for this entry (required).
    /// </summary>
    [Required]
    public int PrimaryMoodId { get; set; }

    [ForeignKey(nameof(PrimaryMoodId))]
    public Mood? PrimaryMood { get; set; }

    /// <summary>
    /// Optional first secondary mood.
    /// </summary>
    public int? SecondaryMood1Id { get; set; }

    [ForeignKey(nameof(SecondaryMood1Id))]
    public Mood? SecondaryMood1 { get; set; }

    /// <summary>
    /// Optional second secondary mood.
    /// </summary>
    public int? SecondaryMood2Id { get; set; }

    [ForeignKey(nameof(SecondaryMood2Id))]
    public Mood? SecondaryMood2 { get; set; }

    /// <summary>
    /// Tags associated with this entry.
    /// </summary>
    public ICollection<JournalEntryTag> JournalEntryTags { get; set; } = new List<JournalEntryTag>();
}
