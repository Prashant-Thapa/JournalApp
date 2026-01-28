using Microsoft.EntityFrameworkCore;
using MauiApp1.Data;
using MauiApp1.Models;

namespace MauiApp1.Services;

/// <summary>
/// Implementation of journal entry operations.
/// </summary>
public class JournalService : IJournalService
{
    private readonly JournalDbContext _context;
    private readonly IStreakService _streakService;

    public JournalService(JournalDbContext context, IStreakService streakService)
    {
        _context = context;
        _streakService = streakService;
    }

    public async Task<List<JournalEntry>> GetAllEntriesAsync()
    {
        return await _context.JournalEntries
            .Include(e => e.PrimaryMood)
            .Include(e => e.SecondaryMood1)
            .Include(e => e.SecondaryMood2)
            .Include(e => e.JournalEntryTags)
                .ThenInclude(jet => jet.Tag)
            .OrderByDescending(e => e.EntryDate)
            .ToListAsync();
    }

    public async Task<JournalEntry?> GetEntryByIdAsync(int id)
    {
        return await _context.JournalEntries
            .Include(e => e.PrimaryMood)
            .Include(e => e.SecondaryMood1)
            .Include(e => e.SecondaryMood2)
            .Include(e => e.JournalEntryTags)
                .ThenInclude(jet => jet.Tag)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<JournalEntry?> GetEntryByDateAsync(DateTime date)
    {
        var dateOnly = date.Date;
        return await _context.JournalEntries
            .Include(e => e.PrimaryMood)
            .Include(e => e.SecondaryMood1)
            .Include(e => e.SecondaryMood2)
            .Include(e => e.JournalEntryTags)
                .ThenInclude(jet => jet.Tag)
            .FirstOrDefaultAsync(e => e.EntryDate.Date == dateOnly);
    }

    public async Task<JournalEntry> CreateEntryAsync(JournalEntry entry)
    {
        // Ensure only one entry per day
        var existingEntry = await GetEntryByDateAsync(entry.EntryDate);
        if (existingEntry != null)
        {
            throw new InvalidOperationException("An entry already exists for this date.");
        }

        // Set system timestamps
        entry.CreatedAt = DateTime.UtcNow;
        entry.UpdatedAt = DateTime.UtcNow;
        entry.EntryDate = entry.EntryDate.Date; // Ensure only date part is stored

        // Calculate word count
        entry.WordCount = CalculateWordCount(entry.Content);

        _context.JournalEntries.Add(entry);
        await _context.SaveChangesAsync();

        // Update streak after creating entry
        await _streakService.UpdateStreakAsync();

        return entry;
    }

    public async Task<JournalEntry> UpdateEntryAsync(JournalEntry entry)
    {
        var existingEntry = await _context.JournalEntries.FindAsync(entry.Id);
        if (existingEntry == null)
        {
            throw new InvalidOperationException("Entry not found.");
        }

        // Update properties
        existingEntry.Title = entry.Title;
        existingEntry.Content = entry.Content;
        existingEntry.UpdatedAt = DateTime.UtcNow;
        existingEntry.WordCount = CalculateWordCount(entry.Content);
        existingEntry.PrimaryMoodId = entry.PrimaryMoodId;
        existingEntry.SecondaryMood1Id = entry.SecondaryMood1Id;
        existingEntry.SecondaryMood2Id = entry.SecondaryMood2Id;

        await _context.SaveChangesAsync();

        // Reload with includes
        return (await GetEntryByIdAsync(entry.Id))!;
    }

    public async Task<bool> DeleteEntryAsync(int id)
    {
        var entry = await _context.JournalEntries.FindAsync(id);
        if (entry == null)
        {
            return false;
        }

        _context.JournalEntries.Remove(entry);
        await _context.SaveChangesAsync();

        // Update streak after deleting entry
        await _streakService.UpdateStreakAsync();

        return true;
    }

    public async Task<bool> EntryExistsForDateAsync(DateTime date)
    {
        var dateOnly = date.Date;
        return await _context.JournalEntries.AnyAsync(e => e.EntryDate.Date == dateOnly);
    }

    public async Task<(List<JournalEntry> Entries, int TotalCount)> GetPaginatedEntriesAsync(int page, int pageSize)
    {
        var totalCount = await _context.JournalEntries.CountAsync();

        var entries = await _context.JournalEntries
            .Include(e => e.PrimaryMood)
            .Include(e => e.SecondaryMood1)
            .Include(e => e.SecondaryMood2)
            .Include(e => e.JournalEntryTags)
                .ThenInclude(jet => jet.Tag)
            .OrderByDescending(e => e.EntryDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (entries, totalCount);
    }

    public async Task<List<JournalEntry>> SearchEntriesAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return await GetAllEntriesAsync();
        }

        var lowerSearchTerm = searchTerm.ToLower();

        return await _context.JournalEntries
            .Include(e => e.PrimaryMood)
            .Include(e => e.SecondaryMood1)
            .Include(e => e.SecondaryMood2)
            .Include(e => e.JournalEntryTags)
                .ThenInclude(jet => jet.Tag)
            .Where(e => e.Title.ToLower().Contains(lowerSearchTerm) ||
                       e.Content.ToLower().Contains(lowerSearchTerm))
            .OrderByDescending(e => e.EntryDate)
            .ToListAsync();
    }

    public async Task<List<JournalEntry>> FilterEntriesAsync(
        DateTime? startDate,
        DateTime? endDate,
        List<int>? moodIds,
        List<int>? tagIds)
    {
        var query = _context.JournalEntries
            .Include(e => e.PrimaryMood)
            .Include(e => e.SecondaryMood1)
            .Include(e => e.SecondaryMood2)
            .Include(e => e.JournalEntryTags)
                .ThenInclude(jet => jet.Tag)
            .AsQueryable();

        if (startDate.HasValue)
        {
            query = query.Where(e => e.EntryDate >= startDate.Value.Date);
        }

        if (endDate.HasValue)
        {
            query = query.Where(e => e.EntryDate <= endDate.Value.Date);
        }

        if (moodIds != null && moodIds.Count > 0)
        {
            query = query.Where(e => moodIds.Contains(e.PrimaryMoodId) ||
                                    (e.SecondaryMood1Id.HasValue && moodIds.Contains(e.SecondaryMood1Id.Value)) ||
                                    (e.SecondaryMood2Id.HasValue && moodIds.Contains(e.SecondaryMood2Id.Value)));
        }

        if (tagIds != null && tagIds.Count > 0)
        {
            query = query.Where(e => e.JournalEntryTags.Any(jet => tagIds.Contains(jet.TagId)));
        }

        return await query.OrderByDescending(e => e.EntryDate).ToListAsync();
    }

    public async Task<List<JournalEntry>> GetEntriesForMonthAsync(int year, int month)
    {
        return await _context.JournalEntries
            .Include(e => e.PrimaryMood)
            .Include(e => e.SecondaryMood1)
            .Include(e => e.SecondaryMood2)
            .Include(e => e.JournalEntryTags)
                .ThenInclude(jet => jet.Tag)
            .Where(e => e.EntryDate.Year == year && e.EntryDate.Month == month)
            .OrderByDescending(e => e.EntryDate)
            .ToListAsync();
    }

    public async Task<List<JournalEntry>> GetEntriesByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.JournalEntries
            .Include(e => e.PrimaryMood)
            .Include(e => e.SecondaryMood1)
            .Include(e => e.SecondaryMood2)
            .Include(e => e.JournalEntryTags)
                .ThenInclude(jet => jet.Tag)
            .Where(e => e.EntryDate >= startDate.Date && e.EntryDate <= endDate.Date)
            .OrderByDescending(e => e.EntryDate)
            .ToListAsync();
    }

    public async Task<int> GetTotalWordCountAsync()
    {
        return await _context.JournalEntries.SumAsync(e => e.WordCount);
    }

    public async Task<Dictionary<DateTime, int>> GetWordCountTrendAsync(int days)
    {
        var startDate = DateTime.Today.AddDays(-days);

        var entries = await _context.JournalEntries
            .Where(e => e.EntryDate >= startDate)
            .Select(e => new { e.EntryDate, e.WordCount })
            .ToListAsync();

        return entries.ToDictionary(e => e.EntryDate.Date, e => e.WordCount);
    }

    private static int CalculateWordCount(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return 0;
        }

        // Remove markdown syntax for accurate word count
        var cleanContent = System.Text.RegularExpressions.Regex.Replace(content, @"[#*_\[\]()>`~\-]", " ");
        var words = cleanContent.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        return words.Length;
    }
}
