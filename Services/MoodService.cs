using Microsoft.EntityFrameworkCore;
using MauiApp1.Data;
using MauiApp1.Models;

namespace MauiApp1.Services;

/// <summary>
/// Implementation of mood operations.
/// </summary>
public class MoodService : IMoodService
{
    private readonly JournalDbContext _context;

    public MoodService(JournalDbContext context)
    {
        _context = context;
    }

    public async Task<List<Mood>> GetAllMoodsAsync()
    {
        return await _context.Moods
            .OrderBy(m => m.DisplayOrder)
            .ToListAsync();
    }

    public async Task<Mood?> GetMoodByIdAsync(int id)
    {
        return await _context.Moods.FindAsync(id);
    }

    public async Task<Dictionary<Mood, int>> GetMoodDistributionAsync()
    {
        var distribution = new Dictionary<Mood, int>();

        // Count primary moods
        var primaryCounts = await _context.JournalEntries
            .GroupBy(e => e.PrimaryMoodId)
            .Select(g => new { MoodId = g.Key, Count = g.Count() })
            .ToListAsync();

        // Count secondary mood 1
        var secondary1Counts = await _context.JournalEntries
            .Where(e => e.SecondaryMood1Id.HasValue)
            .GroupBy(e => e.SecondaryMood1Id!.Value)
            .Select(g => new { MoodId = g.Key, Count = g.Count() })
            .ToListAsync();

        // Count secondary mood 2
        var secondary2Counts = await _context.JournalEntries
            .Where(e => e.SecondaryMood2Id.HasValue)
            .GroupBy(e => e.SecondaryMood2Id!.Value)
            .Select(g => new { MoodId = g.Key, Count = g.Count() })
            .ToListAsync();

        var moods = await GetAllMoodsAsync();

        foreach (var mood in moods)
        {
            var count = primaryCounts.FirstOrDefault(c => c.MoodId == mood.Id)?.Count ?? 0;
            count += secondary1Counts.FirstOrDefault(c => c.MoodId == mood.Id)?.Count ?? 0;
            count += secondary2Counts.FirstOrDefault(c => c.MoodId == mood.Id)?.Count ?? 0;

            if (count > 0)
            {
                distribution[mood] = count;
            }
        }

        return distribution;
    }

    public async Task<List<(Mood Mood, int Count)>> GetFrequentMoodsAsync(int count)
    {
        var distribution = await GetMoodDistributionAsync();

        return distribution
            .OrderByDescending(kvp => kvp.Value)
            .Take(count)
            .Select(kvp => (kvp.Key, kvp.Value))
            .ToList();
    }
}
