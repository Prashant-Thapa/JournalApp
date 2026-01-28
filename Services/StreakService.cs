using Microsoft.EntityFrameworkCore;
using MauiApp1.Data;
using MauiApp1.Models;

namespace MauiApp1.Services;

/// <summary>
/// Implementation of streak tracking operations.
/// </summary>
public class StreakService : IStreakService
{
    private readonly JournalDbContext _context;

    public StreakService(JournalDbContext context)
    {
        _context = context;
    }

    public async Task<StreakInfo> GetStreakInfoAsync()
    {
        var streakInfo = await _context.StreakInfo.FirstOrDefaultAsync();
        if (streakInfo == null)
        {
            streakInfo = new StreakInfo();
            _context.StreakInfo.Add(streakInfo);
            await _context.SaveChangesAsync();
        }

        return streakInfo;
    }

    public async Task UpdateStreakAsync()
    {
        await RecalculateStreaksAsync();
    }

    public async Task RecalculateStreaksAsync()
    {
        var streakInfo = await GetStreakInfoAsync();

        // Get all entry dates sorted
        var entryDates = await _context.JournalEntries
            .Select(e => e.EntryDate.Date)
            .OrderBy(d => d)
            .ToListAsync();

        if (entryDates.Count == 0)
        {
            streakInfo.CurrentStreak = 0;
            streakInfo.LongestStreak = 0;
            streakInfo.TotalMissedDays = 0;
            streakInfo.TotalEntries = 0;
            streakInfo.LastEntryDate = null;
            streakInfo.StartDate = null;
            await _context.SaveChangesAsync();
            return;
        }

        streakInfo.TotalEntries = entryDates.Count;
        streakInfo.StartDate = entryDates.First();
        streakInfo.LastEntryDate = entryDates.Last();

        // Calculate current streak (from today or last entry going backwards)
        var today = DateTime.Today;
        var currentStreak = 0;
        var checkDate = today;

        // Check if there's an entry today
        if (entryDates.Contains(today))
        {
            currentStreak = 1;
            checkDate = today.AddDays(-1);
        }
        else if (entryDates.Contains(today.AddDays(-1)))
        {
            // If no entry today but entry yesterday, streak is from yesterday
            currentStreak = 1;
            checkDate = today.AddDays(-2);
        }
        else
        {
            // Streak is broken
            currentStreak = 0;
        }

        // Count consecutive days backwards
        if (currentStreak > 0)
        {
            while (entryDates.Contains(checkDate))
            {
                currentStreak++;
                checkDate = checkDate.AddDays(-1);
            }
        }

        streakInfo.CurrentStreak = currentStreak;

        // Calculate longest streak
        var longestStreak = 0;
        var tempStreak = 1;

        for (var i = 1; i < entryDates.Count; i++)
        {
            var daysDiff = (entryDates[i] - entryDates[i - 1]).Days;

            if (daysDiff == 1)
            {
                tempStreak++;
            }
            else
            {
                longestStreak = Math.Max(longestStreak, tempStreak);
                tempStreak = 1;
            }
        }

        longestStreak = Math.Max(longestStreak, tempStreak);
        streakInfo.LongestStreak = Math.Max(longestStreak, currentStreak);

        // Calculate missed days (days between first entry and today with no entry)
        var firstEntryDate = entryDates.First();
        var totalDays = (today - firstEntryDate).Days + 1;
        streakInfo.TotalMissedDays = totalDays - entryDates.Count;

        await _context.SaveChangesAsync();
    }

    public async Task<List<DateTime>> GetEntryDatesForMonthAsync(int year, int month)
    {
        return await _context.JournalEntries
            .Where(e => e.EntryDate.Year == year && e.EntryDate.Month == month)
            .Select(e => e.EntryDate.Date)
            .ToListAsync();
    }

    public async Task<int> GetMissedDaysCountAsync(DateTime startDate, DateTime endDate)
    {
        var totalDays = (endDate - startDate).Days + 1;

        var entriesCount = await _context.JournalEntries
            .Where(e => e.EntryDate >= startDate.Date && e.EntryDate <= endDate.Date)
            .CountAsync();

        return totalDays - entriesCount;
    }
}
