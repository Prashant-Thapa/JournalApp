using MauiApp1.Models;

namespace MauiApp1.Services;

/// <summary>
/// Interface for mood operations.
/// </summary>
public interface IMoodService
{
    /// <summary>
    /// Gets all available moods.
    /// </summary>
    Task<List<Mood>> GetAllMoodsAsync();

    /// <summary>
    /// Gets a mood by ID.
    /// </summary>
    Task<Mood?> GetMoodByIdAsync(int id);

    /// <summary>
    /// Gets mood distribution statistics.
    /// </summary>
    Task<Dictionary<Mood, int>> GetMoodDistributionAsync();

    /// <summary>
    /// Gets the most frequent moods.
    /// </summary>
    Task<List<(Mood Mood, int Count)>> GetFrequentMoodsAsync(int count);
}
