using MauiApp1.Models;

namespace MauiApp1.Services;

/// <summary>
/// Interface for journal entry operations.
/// </summary>
public interface IJournalService
{
    /// <summary>
    /// Gets all journal entries.
    /// </summary>
    Task<List<JournalEntry>> GetAllEntriesAsync();

    /// <summary>
    /// Gets a journal entry by ID.
    /// </summary>
    Task<JournalEntry?> GetEntryByIdAsync(int id);

    /// <summary>
    /// Gets a journal entry by date.
    /// </summary>
    Task<JournalEntry?> GetEntryByDateAsync(DateTime date);

    /// <summary>
    /// Creates a new journal entry.
    /// </summary>
    Task<JournalEntry> CreateEntryAsync(JournalEntry entry);

    /// <summary>
    /// Updates an existing journal entry.
    /// </summary>
    Task<JournalEntry> UpdateEntryAsync(JournalEntry entry);

    /// <summary>
    /// Deletes a journal entry.
    /// </summary>
    Task<bool> DeleteEntryAsync(int id);

    /// <summary>
    /// Checks if an entry exists for a specific date.
    /// </summary>
    Task<bool> EntryExistsForDateAsync(DateTime date);

    /// <summary>
    /// Gets paginated journal entries.
    /// </summary>
    Task<(List<JournalEntry> Entries, int TotalCount)> GetPaginatedEntriesAsync(int page, int pageSize);

    /// <summary>
    /// Searches entries by title or content.
    /// </summary>
    Task<List<JournalEntry>> SearchEntriesAsync(string searchTerm);

    /// <summary>
    /// Filters entries by various criteria.
    /// </summary>
    Task<List<JournalEntry>> FilterEntriesAsync(DateTime? startDate, DateTime? endDate, List<int>? moodIds, List<int>? tagIds);

    /// <summary>
    /// Gets entries for a specific month.
    /// </summary>
    Task<List<JournalEntry>> GetEntriesForMonthAsync(int year, int month);

    /// <summary>
    /// Gets entries within a date range.
    /// </summary>
    Task<List<JournalEntry>> GetEntriesByDateRangeAsync(DateTime startDate, DateTime endDate);

    /// <summary>
    /// Gets the total word count for all entries.
    /// </summary>
    Task<int> GetTotalWordCountAsync();

    /// <summary>
    /// Gets word count trend data.
    /// </summary>
    Task<Dictionary<DateTime, int>> GetWordCountTrendAsync(int days);
}
