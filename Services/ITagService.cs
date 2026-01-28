using MauiApp1.Models;

namespace MauiApp1.Services;

/// <summary>
/// Interface for tag operations.
/// </summary>
public interface ITagService
{
    /// <summary>
    /// Gets all tags.
    /// </summary>
    Task<List<Tag>> GetAllTagsAsync();

    /// <summary>
    /// Gets a tag by ID.
    /// </summary>
    Task<Tag?> GetTagByIdAsync(int id);

    /// <summary>
    /// Creates a new custom tag.
    /// </summary>
    Task<Tag> CreateTagAsync(Tag tag);

    /// <summary>
    /// Deletes a tag.
    /// </summary>
    Task<bool> DeleteTagAsync(int id);

    /// <summary>
    /// Gets tag usage statistics.
    /// </summary>
    Task<Dictionary<Tag, int>> GetTagUsageAsync();

    /// <summary>
    /// Gets the most used tags.
    /// </summary>
    Task<List<(Tag Tag, int Count)>> GetMostUsedTagsAsync(int count);

    /// <summary>
    /// Adds tags to an entry.
    /// </summary>
    Task AddTagsToEntryAsync(int entryId, List<int> tagIds);

    /// <summary>
    /// Removes tags from an entry.
    /// </summary>
    Task RemoveTagsFromEntryAsync(int entryId, List<int> tagIds);

    /// <summary>
    /// Updates tags for an entry.
    /// </summary>
    Task UpdateEntryTagsAsync(int entryId, List<int> tagIds);
}
