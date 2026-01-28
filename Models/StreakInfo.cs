using System.ComponentModel.DataAnnotations;

namespace MauiApp1.Models;

/// <summary>
/// Tracks journaling streak information.
/// </summary>
public class StreakInfo
{
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Current consecutive days streak.
    /// </summary>
    public int CurrentStreak { get; set; } = 0;

    /// <summary>
    /// Longest streak ever achieved.
    /// </summary>
    public int LongestStreak { get; set; } = 0;

    /// <summary>
    /// Total number of missed days.
    /// </summary>
    public int TotalMissedDays { get; set; } = 0;

    /// <summary>
    /// Date of the last journal entry.
    /// </summary>
    public DateTime? LastEntryDate { get; set; }

    /// <summary>
    /// Date when the user started journaling.
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// Total number of entries.
    /// </summary>
    public int TotalEntries { get; set; } = 0;
}
