using MauiApp1.Models;
using System.Text;

namespace MauiApp1.Services;

/// <summary>
/// Implementation of export operations using text format.
/// </summary>
public class ExportService : IExportService
{
    private readonly IJournalService _journalService;

    public ExportService(IJournalService journalService)
    {
        _journalService = journalService;
    }

    public Task<byte[]> ExportToPdfAsync(List<JournalEntry> entries)
    {
        var sb = new StringBuilder();
        
        // Header
        sb.AppendLine("╔══════════════════════════════════════════════════════════════╗");
        sb.AppendLine("║                    JOURNAL ENTRIES                           ║");
        sb.AppendLine("╚══════════════════════════════════════════════════════════════╝");
        sb.AppendLine();

        if (entries == null || !entries.Any())
        {
            sb.AppendLine("No entries found.");
        }
        else
        {
            sb.AppendLine($"Total Entries: {entries.Count}");
            sb.AppendLine($"Total Words: {entries.Sum(e => e.WordCount)}");
            sb.AppendLine();

            foreach (var entry in entries.OrderByDescending(e => e.EntryDate))
            {
                ComposeEntry(sb, entry);
            }
        }

        sb.AppendLine();
        sb.AppendLine($"Generated on: {DateTime.Now:dd MMM yyyy HH:mm:ss}");

        return Task.FromResult(Encoding.UTF8.GetBytes(sb.ToString()));
    }

    public async Task<byte[]> ExportDateRangeToPdfAsync(DateTime startDate, DateTime endDate)
    {
        var entries = await _journalService.GetEntriesByDateRangeAsync(startDate, endDate);
        return await ExportToPdfAsync(entries);
    }

    public async Task<string> SavePdfToDeviceAsync(byte[] data, string fileName)
    {
        try
        {
            // Change extension to .txt
            fileName = Path.ChangeExtension(fileName, ".txt");
            
            var folderPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

#if ANDROID
            folderPath = Android.OS.Environment.GetExternalStoragePublicDirectory(Android.OS.Environment.DirectoryDocuments)?.AbsolutePath ?? folderPath;
#elif IOS || MACCATALYST
            folderPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
#endif

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            var filePath = Path.Combine(folderPath, fileName);

            await File.WriteAllBytesAsync(filePath, data);

            return filePath;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error saving file: {ex.Message}");
            throw;
        }
    }

    private void ComposeEntry(StringBuilder sb, JournalEntry entry)
    {
        sb.AppendLine("════════════════════════════════════════════════════════════════");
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
        
        var contentLines = (entry.Content ?? "").Split('\n');
        foreach (var line in contentLines)
        {
            sb.AppendLine($"  {line}");
        }
        
        sb.AppendLine("└──────────────────────────────────────────────────────────────┘");
        sb.AppendLine();
    }
}
