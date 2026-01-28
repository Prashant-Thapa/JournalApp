using Microsoft.EntityFrameworkCore;
using MauiApp1.Models;

namespace MauiApp1.Data;

/// <summary>
/// Handles database initialization and seeding.
/// </summary>
public class DatabaseInitializer
{
    private readonly JournalDbContext _context;

    public DatabaseInitializer(JournalDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Ensures the database is created and properly initialized.
    /// </summary>
    public async Task InitializeAsync()
    {
        try
        {
            // Ensure database is created
            await _context.Database.EnsureCreatedAsync();

            // Check if we need to seed data
            if (!await _context.Moods.AnyAsync())
            {
                await SeedMoodsAsync();
            }

            if (!await _context.Tags.AnyAsync())
            {
                await SeedTagsAsync();
            }

            if (!await _context.UserSettings.AnyAsync())
            {
                await SeedUserSettingsAsync();
            }

            if (!await _context.StreakInfo.AnyAsync())
            {
                await SeedStreakInfoAsync();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Database initialization error: {ex.Message}");
            throw;
        }
    }

    private async Task SeedMoodsAsync()
    {
        var moods = new List<Mood>
        {
            new() { Name = "Happy", Emoji = "😊", Color = "#FFD700", IsSystemDefined = true, DisplayOrder = 1 },
            new() { Name = "Sad", Emoji = "😢", Color = "#4169E1", IsSystemDefined = true, DisplayOrder = 2 },
            new() { Name = "Anxious", Emoji = "😰", Color = "#FF6347", IsSystemDefined = true, DisplayOrder = 3 },
            new() { Name = "Calm", Emoji = "😌", Color = "#98FB98", IsSystemDefined = true, DisplayOrder = 4 },
            new() { Name = "Excited", Emoji = "🤩", Color = "#FF69B4", IsSystemDefined = true, DisplayOrder = 5 },
            new() { Name = "Angry", Emoji = "😠", Color = "#DC143C", IsSystemDefined = true, DisplayOrder = 6 },
            new() { Name = "Grateful", Emoji = "🙏", Color = "#9370DB", IsSystemDefined = true, DisplayOrder = 7 },
            new() { Name = "Tired", Emoji = "😴", Color = "#708090", IsSystemDefined = true, DisplayOrder = 8 },
            new() { Name = "Motivated", Emoji = "💪", Color = "#32CD32", IsSystemDefined = true, DisplayOrder = 9 },
            new() { Name = "Confused", Emoji = "😕", Color = "#DEB887", IsSystemDefined = true, DisplayOrder = 10 },
            new() { Name = "Hopeful", Emoji = "🌟", Color = "#87CEEB", IsSystemDefined = true, DisplayOrder = 11 },
            new() { Name = "Stressed", Emoji = "😫", Color = "#CD5C5C", IsSystemDefined = true, DisplayOrder = 12 }
        };

        await _context.Moods.AddRangeAsync(moods);
        await _context.SaveChangesAsync();
    }

    private async Task SeedTagsAsync()
    {
        var tags = new List<Tag>
        {
            new() { Name = "Work", Color = "#3498db", IsPrebuilt = true },
            new() { Name = "Personal", Color = "#e74c3c", IsPrebuilt = true },
            new() { Name = "Health", Color = "#2ecc71", IsPrebuilt = true },
            new() { Name = "Family", Color = "#9b59b6", IsPrebuilt = true },
            new() { Name = "Travel", Color = "#f39c12", IsPrebuilt = true },
            new() { Name = "Goals", Color = "#1abc9c", IsPrebuilt = true },
            new() { Name = "Relationships", Color = "#e91e63", IsPrebuilt = true },
            new() { Name = "Reflection", Color = "#607d8b", IsPrebuilt = true },
            new() { Name = "Achievements", Color = "#ff9800", IsPrebuilt = true },
            new() { Name = "Challenges", Color = "#795548", IsPrebuilt = true }
        };

        await _context.Tags.AddRangeAsync(tags);
        await _context.SaveChangesAsync();
    }

    private async Task SeedUserSettingsAsync()
    {
        var settings = new UserSettings
        {
            IsPinEnabled = false,
            Theme = "light",
            PrimaryColor = "#512BD4",
            SecondaryColor = "#DFD8F7"
        };

        await _context.UserSettings.AddAsync(settings);
        await _context.SaveChangesAsync();
    }

    private async Task SeedStreakInfoAsync()
    {
        var streakInfo = new StreakInfo
        {
            CurrentStreak = 0,
            LongestStreak = 0,
            TotalMissedDays = 0,
            TotalEntries = 0
        };

        await _context.StreakInfo.AddAsync(streakInfo);
        await _context.SaveChangesAsync();
    }
}
