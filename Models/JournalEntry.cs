using System.ComponentModel.DataAnnotations;

namespace JournalApp.Models;

public class JournalEntry
{
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = "";

    [Required]
    public string Content { get; set; } = "";

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
