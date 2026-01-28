using Microsoft.EntityFrameworkCore;
using MauiApp1.Data;
using MauiApp1.Models;

namespace MauiApp1.Services;

/// <summary>
/// Implementation of tag operations.
/// </summary>
public class TagService : ITagService
{
    private readonly JournalDbContext _context;

    public TagService(JournalDbContext context)
    {
        _context = context;
    }

    public async Task<List<Tag>> GetAllTagsAsync()
    {
        return await _context.Tags
            .OrderBy(t => t.IsPrebuilt ? 0 : 1)
            .ThenBy(t => t.Name)
            .ToListAsync();
    }

    public async Task<Tag?> GetTagByIdAsync(int id)
    {
        return await _context.Tags.FindAsync(id);
    }

    public async Task<Tag> CreateTagAsync(Tag tag)
    {
        // Check for duplicate names
        var existingTag = await _context.Tags.FirstOrDefaultAsync(t => t.Name.ToLower() == tag.Name.ToLower());
        if (existingTag != null)
        {
            throw new InvalidOperationException("A tag with this name already exists.");
        }

        tag.IsPrebuilt = false;
        _context.Tags.Add(tag);
        await _context.SaveChangesAsync();

        return tag;
    }

    public async Task<bool> DeleteTagAsync(int id)
    {
        var tag = await _context.Tags.FindAsync(id);
        if (tag == null)
        {
            return false;
        }

        // Remove all associations
        var associations = await _context.JournalEntryTags
            .Where(jet => jet.TagId == id)
            .ToListAsync();

        _context.JournalEntryTags.RemoveRange(associations);
        _context.Tags.Remove(tag);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<Dictionary<Tag, int>> GetTagUsageAsync()
    {
        var tagCounts = await _context.JournalEntryTags
            .GroupBy(jet => jet.TagId)
            .Select(g => new { TagId = g.Key, Count = g.Count() })
            .ToListAsync();

        var tags = await GetAllTagsAsync();
        var usage = new Dictionary<Tag, int>();

        foreach (var tag in tags)
        {
            var count = tagCounts.FirstOrDefault(tc => tc.TagId == tag.Id)?.Count ?? 0;
            if (count > 0)
            {
                usage[tag] = count;
            }
        }

        return usage;
    }

    public async Task<List<(Tag Tag, int Count)>> GetMostUsedTagsAsync(int count)
    {
        var usage = await GetTagUsageAsync();

        return usage
            .OrderByDescending(kvp => kvp.Value)
            .Take(count)
            .Select(kvp => (kvp.Key, kvp.Value))
            .ToList();
    }

    public async Task AddTagsToEntryAsync(int entryId, List<int> tagIds)
    {
        foreach (var tagId in tagIds)
        {
            // Check if association already exists
            var existingAssociation = await _context.JournalEntryTags
                .FirstOrDefaultAsync(jet => jet.JournalEntryId == entryId && jet.TagId == tagId);

            if (existingAssociation == null)
            {
                _context.JournalEntryTags.Add(new JournalEntryTag
                {
                    JournalEntryId = entryId,
                    TagId = tagId
                });
            }
        }

        await _context.SaveChangesAsync();
    }

    public async Task RemoveTagsFromEntryAsync(int entryId, List<int> tagIds)
    {
        var associations = await _context.JournalEntryTags
            .Where(jet => jet.JournalEntryId == entryId && tagIds.Contains(jet.TagId))
            .ToListAsync();

        _context.JournalEntryTags.RemoveRange(associations);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateEntryTagsAsync(int entryId, List<int> tagIds)
    {
        // Remove all existing tags
        var existingAssociations = await _context.JournalEntryTags
            .Where(jet => jet.JournalEntryId == entryId)
            .ToListAsync();

        _context.JournalEntryTags.RemoveRange(existingAssociations);

        // Add new tags
        foreach (var tagId in tagIds)
        {
            _context.JournalEntryTags.Add(new JournalEntryTag
            {
                JournalEntryId = entryId,
                TagId = tagId
            });
        }

        await _context.SaveChangesAsync();
    }
}
