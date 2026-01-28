using MauiApp1.Models;
using System.Text;

namespace MauiApp1.Services;

public class PdfExportService
{
    /// <summary>
    /// Generates a formatted text export of journal entries.
    /// Returns the content as UTF-8 bytes (for .txt file).
    /// </summary>
    public byte[] GenerateJournalPdf(List<JournalEntry> entries, DateTime start, DateTime end)
    {
        var sb = new StringBuilder();
        
        // Header
        sb.AppendLine("╔══════════════════════════════════════════════════════════════╗");
        sb.AppendLine($"║              JOURNAL EXPORT                                  ║");
        sb.AppendLine($"║         {start:dd MMM yyyy} - {end:dd MMM yyyy}                            ║");
        sb.AppendLine("╚══════════════════════════════════════════════════════════════╝");
        sb.AppendLine();

        if (entries == null || !entries.Any())
        {
            sb.AppendLine("No entries found for this date range.");
        }
        else
        {
            sb.AppendLine($"Total Entries: {entries.Count}");
            sb.AppendLine($"Total Words: {entries.Sum(e => e.WordCount)}");
            sb.AppendLine();
            sb.AppendLine("════════════════════════════════════════════════════════════════");
            sb.AppendLine();

            foreach (var entry in entries.OrderByDescending(e => e.EntryDate))
            {
                sb.AppendLine($"📅 {entry.EntryDate:dddd, MMMM dd, yyyy}");
                sb.AppendLine($"📝 {entry.Title ?? "Untitled"}");
                sb.AppendLine("────────────────────────────────────────────────────────────────");
                
                // Moods
                var primaryMood = entry.PrimaryMood != null 
                    ? $"{entry.PrimaryMood.Emoji} {entry.PrimaryMood.Name}" 
                    : "N/A";
                sb.AppendLine($"Primary Mood: {primaryMood}");
                
                var secondaryMoods = new List<string>();
                if (entry.SecondaryMood1 != null) 
                    secondaryMoods.Add($"{entry.SecondaryMood1.Emoji} {entry.SecondaryMood1.Name}");
                if (entry.SecondaryMood2 != null) 
                    secondaryMoods.Add($"{entry.SecondaryMood2.Emoji} {entry.SecondaryMood2.Name}");
                
                sb.AppendLine($"Secondary Moods: {(secondaryMoods.Any() ? string.Join(", ", secondaryMoods) : "None")}");
                
                // Tags
                var tags = entry.JournalEntryTags?
                    .Where(t => t.Tag != null)
                    .Select(t => t.Tag?.Name ?? "")
                    .Where(n => !string.IsNullOrEmpty(n))
                    .ToList() ?? new List<string>();
                sb.AppendLine($"Tags: {(tags.Any() ? string.Join(", ", tags) : "None")}");
                
                sb.AppendLine($"Word Count: {entry.WordCount}");
                sb.AppendLine();
                
                // Content
                sb.AppendLine("Content:");
                sb.AppendLine("┌──────────────────────────────────────────────────────────────┐");
                
                // Indent content lines
                var contentLines = (entry.Content ?? "").Split('\n');
                foreach (var line in contentLines)
                {
                    sb.AppendLine($"  {line}");
                }
                
                sb.AppendLine("└──────────────────────────────────────────────────────────────┘");
                sb.AppendLine();
                sb.AppendLine("════════════════════════════════════════════════════════════════");
                sb.AppendLine();
            }
        }

        // Footer
        sb.AppendLine();
        sb.AppendLine($"Generated on: {DateTime.Now:dd MMM yyyy HH:mm:ss}");
        sb.AppendLine("Exported from: Journal App");

        return Encoding.UTF8.GetBytes(sb.ToString());
    }
}
