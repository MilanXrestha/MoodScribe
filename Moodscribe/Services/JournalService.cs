using Microsoft.EntityFrameworkCore;
using Moodscribe.Common;
using Moodscribe.Data;
using Moodscribe.Entities;
using Moodscribe.Models;

namespace Moodscribe.Services;

public class JournalService : IJournalService
{
    private readonly AppDbContext _context;
    private readonly IStreakService _streakService;

    public JournalService(AppDbContext context, IStreakService streakService)
    {
        _context = context;
        _streakService = streakService;
    }

    public async Task<ServiceResult<JournalEntryDisplayModel>> CreateEntryAsync(int userId, JournalEntryViewModel model)
    {
        try
        {
            var entryDate = DateTime.Today;
            
            // Check if entry already exists for today
            var existingEntry = await _context.JournalEntries
                .FirstOrDefaultAsync(e => e.UserId == userId && e.EntryDate.Date == entryDate);

            if (existingEntry != null)
            {
                return ServiceResult<JournalEntryDisplayModel>.FailureResult(
                    "You already have an entry for today. Please update it instead.");
            }

            var entry = new JournalEntry
            {
                UserId = userId,
                EntryDate = entryDate,
                Title = model.Title,
                Content = model.Content,
                IsMarkdown = model.IsMarkdown,
                PrimaryMoodId = model.PrimaryMoodId,
                SecondaryMood1Id = model.SecondaryMood1Id,
                SecondaryMood2Id = model.SecondaryMood2Id,
                Category = model.Category,
                WordCount = CountWords(model.Content),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.JournalEntries.Add(entry);
            await _context.SaveChangesAsync();

            // Handle tags
            await HandleTagsAsync(entry.Id, userId, model.SelectedTagIds, model.NewCustomTags);

            // Update streak
            await _streakService.UpdateStreakAsync(userId, entryDate);

            // Reload with navigation properties
            var savedEntry = await GetEntryByIdAsync(userId, entry.Id);
            return savedEntry;
        }
        catch (Exception ex)
        {
            return ServiceResult<JournalEntryDisplayModel>.FailureResult($"Error creating entry: {ex.Message}");
        }
    }

    public async Task<ServiceResult<JournalEntryDisplayModel>> UpdateEntryAsync(int userId, int entryId, JournalEntryViewModel model)
    {
        try
        {
            var entry = await _context.JournalEntries
                .FirstOrDefaultAsync(e => e.Id == entryId && e.UserId == userId);

            if (entry == null)
            {
                return ServiceResult<JournalEntryDisplayModel>.FailureResult("Entry not found");
            }

            entry.Title = model.Title;
            entry.Content = model.Content;
            entry.IsMarkdown = model.IsMarkdown;
            entry.PrimaryMoodId = model.PrimaryMoodId;
            entry.SecondaryMood1Id = model.SecondaryMood1Id;
            entry.SecondaryMood2Id = model.SecondaryMood2Id;
            entry.Category = model.Category;
            entry.WordCount = CountWords(model.Content);
            entry.UpdatedAt = DateTime.UtcNow;

            // Remove existing tags
            var existingTags = await _context.EntryTags
                .Where(et => et.JournalEntryId == entryId)
                .ToListAsync();
            _context.EntryTags.RemoveRange(existingTags);

            await _context.SaveChangesAsync();

            // Add new tags
            await HandleTagsAsync(entry.Id, userId, model.SelectedTagIds, model.NewCustomTags);

            var updatedEntry = await GetEntryByIdAsync(userId, entry.Id);
            return updatedEntry;
        }
        catch (Exception ex)
        {
            return ServiceResult<JournalEntryDisplayModel>.FailureResult($"Error updating entry: {ex.Message}");
        }
    }

    public async Task<ServiceResult<bool>> DeleteEntryAsync(int userId, int entryId)
    {
        try
        {
            var entry = await _context.JournalEntries
                .FirstOrDefaultAsync(e => e.Id == entryId && e.UserId == userId);

            if (entry == null)
            {
                return ServiceResult<bool>.FailureResult("Entry not found");
            }

            _context.JournalEntries.Remove(entry);
            await _context.SaveChangesAsync();

            // Recalculate streak
            await _streakService.RecalculateStreakAsync(userId);

            return ServiceResult<bool>.SuccessResult(true);
        }
        catch (Exception ex)
        {
            return ServiceResult<bool>.FailureResult($"Error deleting entry: {ex.Message}");
        }
    }

    public async Task<ServiceResult<JournalEntryDisplayModel>> GetEntryByIdAsync(int userId, int entryId)
    {
        try
        {
            var entry = await _context.JournalEntries
                .Include(e => e.PrimaryMood)
                .Include(e => e.SecondaryMood1)
                .Include(e => e.SecondaryMood2)
                .Include(e => e.EntryTags)
                    .ThenInclude(et => et.Tag)
                .FirstOrDefaultAsync(e => e.Id == entryId && e.UserId == userId);

            if (entry == null)
            {
                return ServiceResult<JournalEntryDisplayModel>.FailureResult("Entry not found");
            }

            var displayModel = MapToDisplayModel(entry);
            return ServiceResult<JournalEntryDisplayModel>.SuccessResult(displayModel);
        }
        catch (Exception ex)
        {
            return ServiceResult<JournalEntryDisplayModel>.FailureResult($"Error retrieving entry: {ex.Message}");
        }
    }

    public async Task<ServiceResult<JournalEntryDisplayModel>> GetEntryByDateAsync(int userId, DateTime date)
    {
        try
        {
            var entry = await _context.JournalEntries
                .Include(e => e.PrimaryMood)
                .Include(e => e.SecondaryMood1)
                .Include(e => e.SecondaryMood2)
                .Include(e => e.EntryTags)
                    .ThenInclude(et => et.Tag)
                .FirstOrDefaultAsync(e => e.UserId == userId && e.EntryDate.Date == date.Date);

            if (entry == null)
            {
                return ServiceResult<JournalEntryDisplayModel>.FailureResult("No entry found for this date");
            }

            var displayModel = MapToDisplayModel(entry);
            return ServiceResult<JournalEntryDisplayModel>.SuccessResult(displayModel);
        }
        catch (Exception ex)
        {
            return ServiceResult<JournalEntryDisplayModel>.FailureResult($"Error retrieving entry: {ex.Message}");
        }
    }

    public async Task<ServiceResult<List<JournalEntryDisplayModel>>> GetEntriesAsync(int userId, int page = 1, int pageSize = 10)
    {
        try
        {
            var entries = await _context.JournalEntries
                .Include(e => e.PrimaryMood)
                .Include(e => e.SecondaryMood1)
                .Include(e => e.SecondaryMood2)
                .Include(e => e.EntryTags)
                    .ThenInclude(et => et.Tag)
                .Where(e => e.UserId == userId)
                .OrderByDescending(e => e.EntryDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var displayModels = entries.Select(MapToDisplayModel).ToList();
            return ServiceResult<List<JournalEntryDisplayModel>>.SuccessResult(displayModels);
        }
        catch (Exception ex)
        {
            return ServiceResult<List<JournalEntryDisplayModel>>.FailureResult($"Error retrieving entries: {ex.Message}");
        }
    }

    public async Task<ServiceResult<List<JournalEntryDisplayModel>>> SearchEntriesAsync(int userId, JournalSearchFilter filter)
    {
        try
        {
            var query = _context.JournalEntries
                .Include(e => e.PrimaryMood)
                .Include(e => e.SecondaryMood1)
                .Include(e => e.SecondaryMood2)
                .Include(e => e.EntryTags)
                    .ThenInclude(et => et.Tag)
                .Where(e => e.UserId == userId)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.SearchText))
            {
                query = query.Where(e => 
                    e.Title.Contains(filter.SearchText) || 
                    e.Content.Contains(filter.SearchText));
            }

            if (filter.StartDate.HasValue)
            {
                query = query.Where(e => e.EntryDate >= filter.StartDate.Value.Date);
            }

            if (filter.EndDate.HasValue)
            {
                query = query.Where(e => e.EntryDate <= filter.EndDate.Value.Date);
            }

            if (filter.MoodIds != null && filter.MoodIds.Any())
            {
                query = query.Where(e => 
                    filter.MoodIds.Contains(e.PrimaryMoodId) ||
                    (e.SecondaryMood1Id.HasValue && filter.MoodIds.Contains(e.SecondaryMood1Id.Value)) ||
                    (e.SecondaryMood2Id.HasValue && filter.MoodIds.Contains(e.SecondaryMood2Id.Value)));
            }

            if (filter.TagIds != null && filter.TagIds.Any())
            {
                query = query.Where(e => e.EntryTags.Any(et => filter.TagIds.Contains(et.TagId)));
            }

            if (!string.IsNullOrWhiteSpace(filter.Category))
            {
                query = query.Where(e => e.Category == filter.Category);
            }

            var entries = await query
                .OrderByDescending(e => e.EntryDate)
                .ToListAsync();

            var displayModels = entries.Select(MapToDisplayModel).ToList();
            return ServiceResult<List<JournalEntryDisplayModel>>.SuccessResult(displayModels);
        }
        catch (Exception ex)
        {
            return ServiceResult<List<JournalEntryDisplayModel>>.FailureResult($"Error searching entries: {ex.Message}");
        }
    }

    public async Task<ServiceResult<bool>> HasEntryForDateAsync(int userId, DateTime date)
    {
        try
        {
            var hasEntry = await _context.JournalEntries
                .AnyAsync(e => e.UserId == userId && e.EntryDate.Date == date.Date);

            return ServiceResult<bool>.SuccessResult(hasEntry);
        }
        catch (Exception ex)
        {
            return ServiceResult<bool>.FailureResult($"Error checking entry: {ex.Message}");
        }
    }

    private async Task HandleTagsAsync(int entryId, int userId, List<int> selectedTagIds, string? newCustomTags)
    {
        // Add selected tags
        if (selectedTagIds.Any())
        {
            var entryTags = selectedTagIds.Select(tagId => new EntryTag
            {
                JournalEntryId = entryId,
                TagId = tagId
            });

            await _context.EntryTags.AddRangeAsync(entryTags);
        }

        // Create and add custom tags
        if (!string.IsNullOrWhiteSpace(newCustomTags))
        {
            var tagNames = newCustomTags.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(t => t.Trim())
                .Where(t => !string.IsNullOrEmpty(t))
                .Distinct();

            foreach (var tagName in tagNames)
            {
                // Check if tag already exists
                var existingTag = await _context.Tags
                    .FirstOrDefaultAsync(t => t.Name == tagName && (t.IsPreDefined || t.UserId == userId));

                if (existingTag == null)
                {
                    // Create new custom tag
                    existingTag = new Tag
                    {
                        Name = tagName,
                        IsPreDefined = false,
                        UserId = userId,
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.Tags.Add(existingTag);
                    await _context.SaveChangesAsync();
                }

                // Add entry tag
                var entryTag = new EntryTag
                {
                    JournalEntryId = entryId,
                    TagId = existingTag.Id
                };

                _context.EntryTags.Add(entryTag);
            }
        }

        await _context.SaveChangesAsync();
    }

    private JournalEntryDisplayModel MapToDisplayModel(JournalEntry entry)
    {
        return new JournalEntryDisplayModel
        {
            Id = entry.Id,
            EntryDate = entry.EntryDate,
            Title = entry.Title,
            Content = entry.Content,
            ContentPreview = GetContentPreview(entry.Content, 150),
            IsMarkdown = entry.IsMarkdown,
            WordCount = entry.WordCount,
            Category = entry.Category,
            CreatedAt = entry.CreatedAt,
            UpdatedAt = entry.UpdatedAt,
            PrimaryMood = new MoodDisplayModel
            {
                Id = entry.PrimaryMood.Id,
                Name = entry.PrimaryMood.Name,
                Category = entry.PrimaryMood.Category.ToString(),
                Emoji = entry.PrimaryMood.Emoji
            },
            SecondaryMood1 = entry.SecondaryMood1 != null ? new MoodDisplayModel
            {
                Id = entry.SecondaryMood1.Id,
                Name = entry.SecondaryMood1.Name,
                Category = entry.SecondaryMood1.Category.ToString(),
                Emoji = entry.SecondaryMood1.Emoji
            } : null,
            SecondaryMood2 = entry.SecondaryMood2 != null ? new MoodDisplayModel
            {
                Id = entry.SecondaryMood2.Id,
                Name = entry.SecondaryMood2.Name,
                Category = entry.SecondaryMood2.Category.ToString(),
                Emoji = entry.SecondaryMood2.Emoji
            } : null,
            Tags = entry.EntryTags.Select(et => new TagDisplayModel
            {
                Id = et.Tag.Id,
                Name = et.Tag.Name,
                IsPreDefined = et.Tag.IsPreDefined
            }).ToList()
        };
    }

    private int CountWords(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return 0;

        return text.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;
    }

    private string GetContentPreview(string content, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(content))
            return string.Empty;

        var plainText = System.Text.RegularExpressions.Regex.Replace(content, @"[#*_\[\]()>`~]", "");
        return plainText.Length <= maxLength 
            ? plainText 
            : plainText.Substring(0, maxLength) + "...";
    }
}