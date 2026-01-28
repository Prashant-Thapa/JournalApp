using MauiApp1.Models;

namespace MauiApp1.Services;

/// <summary>
/// Interface for streak tracking operations.
/// </summary>
public interface IStreakService
{
    /// <summary>
    /// Gets the current streak information.
    /// </summary>
    Task<StreakInfo> GetStreakInfoAsync();

    /// <summary>
    /// Updates streak information after a new entry is created.
    /// </summary>
    Task UpdateStreakAsync();

    /// <summary>
    /// Recalculates all streak statistics.
    /// </summary>
    Task RecalculateStreaksAsync();

    /// <summary>
    /// Gets dates with entries for a specific month.
    /// </summary>
    Task<List<DateTime>> GetEntryDatesForMonthAsync(int year, int month);

    /// <summary>
    /// Gets missed days count for a date range.
    /// </summary>
    Task<int> GetMissedDaysCountAsync(DateTime startDate, DateTime endDate);
}
