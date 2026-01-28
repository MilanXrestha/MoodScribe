// Services/TagService.cs
using Microsoft.EntityFrameworkCore;
using Moodscribe.Common;
using Moodscribe.Data;
using Moodscribe.Entities;
using Moodscribe.Models;

namespace Moodscribe.Services;

public class TagService : ITagService
{
    private readonly AppDbContext _context;

    public TagService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResult<List<TagDisplayModel>>> GetAllTagsAsync(int userId)
    {
        try
        {
            var tags = await _context.Tags
                .Where(t => t.IsPreDefined || t.UserId == userId)
                .OrderBy(t => t.IsPreDefined ? 0 : 1)
                .ThenBy(t => t.Name)
                .ToListAsync();

            var displayModels = tags.Select(t => new TagDisplayModel
            {
                Id = t.Id,
                Name = t.Name,
                IsPreDefined = t.IsPreDefined
            }).ToList();

            return ServiceResult<List<TagDisplayModel>>.SuccessResult(displayModels);
        }
        catch (Exception ex)
        {
            return ServiceResult<List<TagDisplayModel>>.FailureResult($"Error retrieving tags: {ex.Message}");
        }
    }

    public async Task<ServiceResult<List<TagDisplayModel>>> GetPredefinedTagsAsync()
    {
        try
        {
            var tags = await _context.Tags
                .Where(t => t.IsPreDefined)
                .OrderBy(t => t.Name)
                .ToListAsync();

            var displayModels = tags.Select(t => new TagDisplayModel
            {
                Id = t.Id,
                Name = t.Name,
                IsPreDefined = t.IsPreDefined
            }).ToList();

            return ServiceResult<List<TagDisplayModel>>.SuccessResult(displayModels);
        }
        catch (Exception ex)
        {
            return ServiceResult<List<TagDisplayModel>>.FailureResult($"Error retrieving tags: {ex.Message}");
        }
    }

    public async Task<ServiceResult<List<TagDisplayModel>>> GetUserCustomTagsAsync(int userId)
    {
        try
        {
            var tags = await _context.Tags
                .Where(t => !t.IsPreDefined && t.UserId == userId)
                .OrderBy(t => t.Name)
                .ToListAsync();

            var displayModels = tags.Select(t => new TagDisplayModel
            {
                Id = t.Id,
                Name = t.Name,
                IsPreDefined = t.IsPreDefined
            }).ToList();

            return ServiceResult<List<TagDisplayModel>>.SuccessResult(displayModels);
        }
        catch (Exception ex)
        {
            return ServiceResult<List<TagDisplayModel>>.FailureResult($"Error retrieving tags: {ex.Message}");
        }
    }

    public async Task<ServiceResult<TagDisplayModel>> CreateCustomTagAsync(int userId, string tagName)
    {
        try
        {
            var trimmedName = tagName.Trim();

            if (string.IsNullOrWhiteSpace(trimmedName))
            {
                return ServiceResult<TagDisplayModel>.FailureResult("Tag name cannot be empty");
            }

            var existingTag = await _context.Tags
                .FirstOrDefaultAsync(t => t.Name == trimmedName && (t.IsPreDefined || t.UserId == userId));

            if (existingTag != null)
            {
                return ServiceResult<TagDisplayModel>.FailureResult("Tag already exists");
            }

            var tag = new Tag
            {
                Name = trimmedName,
                IsPreDefined = false,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Tags.Add(tag);
            await _context.SaveChangesAsync();

            var displayModel = new TagDisplayModel
            {
                Id = tag.Id,
                Name = tag.Name,
                IsPreDefined = tag.IsPreDefined
            };

            return ServiceResult<TagDisplayModel>.SuccessResult(displayModel);
        }
        catch (Exception ex)
        {
            return ServiceResult<TagDisplayModel>.FailureResult($"Error creating tag: {ex.Message}");
        }
    }
}