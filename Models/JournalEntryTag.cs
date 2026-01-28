using System.ComponentModel.DataAnnotations;

namespace MauiApp1.Models;

/// <summary>
/// Join table for many-to-many relationship between JournalEntry and Tag.
/// </summary>
public class JournalEntryTag
{
    [Key]
    public int Id { get; set; }

    public int JournalEntryId { get; set; }
    public JournalEntry? JournalEntry { get; set; }

    public int TagId { get; set; }
    public Tag? Tag { get; set; }
}
