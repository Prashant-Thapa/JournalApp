using Microsoft.EntityFrameworkCore;
using MauiApp1.Models;

namespace MauiApp1.Data;

/// <summary>
/// Database context for the Journal application.
/// </summary>
public class JournalDbContext : DbContext
{
    public DbSet<JournalEntry> JournalEntries { get; set; }
    public DbSet<Mood> Moods { get; set; }
    public DbSet<Tag> Tags { get; set; }
    public DbSet<JournalEntryTag> JournalEntryTags { get; set; }
    public DbSet<UserSettings> UserSettings { get; set; }
    public DbSet<StreakInfo> StreakInfo { get; set; }

    public JournalDbContext(DbContextOptions<JournalDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure unique constraint for one entry per day
        modelBuilder.Entity<JournalEntry>()
            .HasIndex(e => e.EntryDate)
            .IsUnique();

        // Configure JournalEntryTag relationships
        modelBuilder.Entity<JournalEntryTag>()
            .HasOne(jet => jet.JournalEntry)
            .WithMany(je => je.JournalEntryTags)
            .HasForeignKey(jet => jet.JournalEntryId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<JournalEntryTag>()
            .HasOne(jet => jet.Tag)
            .WithMany(t => t.JournalEntryTags)
            .HasForeignKey(jet => jet.TagId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure unique constraint for JournalEntryTag
        modelBuilder.Entity<JournalEntryTag>()
            .HasIndex(jet => new { jet.JournalEntryId, jet.TagId })
            .IsUnique();

        // Seed default moods
        modelBuilder.Entity<Mood>().HasData(
            new Mood { Id = 1, Name = "Happy", Emoji = "😊", Color = "#FFD700", IsSystemDefined = true, DisplayOrder = 1 },
            new Mood { Id = 2, Name = "Sad", Emoji = "😢", Color = "#4169E1", IsSystemDefined = true, DisplayOrder = 2 },
            new Mood { Id = 3, Name = "Anxious", Emoji = "😰", Color = "#FF6347", IsSystemDefined = true, DisplayOrder = 3 },
            new Mood { Id = 4, Name = "Calm", Emoji = "😌", Color = "#98FB98", IsSystemDefined = true, DisplayOrder = 4 },
            new Mood { Id = 5, Name = "Excited", Emoji = "🤩", Color = "#FF69B4", IsSystemDefined = true, DisplayOrder = 5 },
            new Mood { Id = 6, Name = "Angry", Emoji = "😠", Color = "#DC143C", IsSystemDefined = true, DisplayOrder = 6 },
            new Mood { Id = 7, Name = "Grateful", Emoji = "🙏", Color = "#9370DB", IsSystemDefined = true, DisplayOrder = 7 },
            new Mood { Id = 8, Name = "Tired", Emoji = "😴", Color = "#708090", IsSystemDefined = true, DisplayOrder = 8 },
            new Mood { Id = 9, Name = "Motivated", Emoji = "💪", Color = "#32CD32", IsSystemDefined = true, DisplayOrder = 9 },
            new Mood { Id = 10, Name = "Confused", Emoji = "😕", Color = "#DEB887", IsSystemDefined = true, DisplayOrder = 10 },
            new Mood { Id = 11, Name = "Hopeful", Emoji = "🌟", Color = "#87CEEB", IsSystemDefined = true, DisplayOrder = 11 },
            new Mood { Id = 12, Name = "Stressed", Emoji = "😫", Color = "#CD5C5C", IsSystemDefined = true, DisplayOrder = 12 }
        );

        // Seed default tags
        modelBuilder.Entity<Tag>().HasData(
            new Tag { Id = 1, Name = "Work", Color = "#3498db", IsPrebuilt = true },
            new Tag { Id = 2, Name = "Personal", Color = "#e74c3c", IsPrebuilt = true },
            new Tag { Id = 3, Name = "Health", Color = "#2ecc71", IsPrebuilt = true },
            new Tag { Id = 4, Name = "Family", Color = "#9b59b6", IsPrebuilt = true },
            new Tag { Id = 5, Name = "Travel", Color = "#f39c12", IsPrebuilt = true },
            new Tag { Id = 6, Name = "Goals", Color = "#1abc9c", IsPrebuilt = true },
            new Tag { Id = 7, Name = "Relationships", Color = "#e91e63", IsPrebuilt = true },
            new Tag { Id = 8, Name = "Reflection", Color = "#607d8b", IsPrebuilt = true },
            new Tag { Id = 9, Name = "Achievements", Color = "#ff9800", IsPrebuilt = true },
            new Tag { Id = 10, Name = "Challenges", Color = "#795548", IsPrebuilt = true }
        );

        // Seed default user settings
        modelBuilder.Entity<UserSettings>().HasData(
            new UserSettings { Id = 1, IsPinEnabled = false, Theme = "light" }
        );

        // Seed default streak info
        modelBuilder.Entity<StreakInfo>().HasData(
            new StreakInfo { Id = 1, CurrentStreak = 0, LongestStreak = 0, TotalMissedDays = 0, TotalEntries = 0 }
        );
    }
}
