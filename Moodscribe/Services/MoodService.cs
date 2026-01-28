// Services/MoodService.cs
using Microsoft.EntityFrameworkCore;
using Moodscribe.Common;
using Moodscribe.Data;
using Moodscribe.Entities;
using Moodscribe.Models;

namespace Moodscribe.Services;

public class MoodService : IMoodService
{
    private readonly AppDbContext _context;

    public MoodService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResult<List<MoodDisplayModel>>> GetAllMoodsAsync()
    {
        try
        {
            var moods = await _context.Moods
                .OrderBy(m => m.SortOrder)
                .ToListAsync();

            var displayModels = moods.Select(m => new MoodDisplayModel
            {
                Id = m.Id,
                Name = m.Name,
                Category = m.Category.ToString(),
                Emoji = m.Emoji
            }).ToList();

            return ServiceResult<List<MoodDisplayModel>>.SuccessResult(displayModels);
        }
        catch (Exception ex)
        {
            return ServiceResult<List<MoodDisplayModel>>.FailureResult($"Error retrieving moods: {ex.Message}");
        }
    }

    public async Task<ServiceResult<List<MoodDisplayModel>>> GetMoodsByCategoryAsync(string category)
    {
        try
        {
            if (!Enum.TryParse<MoodCategory>(category, out var moodCategory))
            {
                return ServiceResult<List<MoodDisplayModel>>.FailureResult("Invalid mood category");
            }

            var moods = await _context.Moods
                .Where(m => m.Category == moodCategory)
                .OrderBy(m => m.SortOrder)
                .ToListAsync();

            var displayModels = moods.Select(m => new MoodDisplayModel
            {
                Id = m.Id,
                Name = m.Name,
                Category = m.Category.ToString(),
                Emoji = m.Emoji
            }).ToList();

            return ServiceResult<List<MoodDisplayModel>>.SuccessResult(displayModels);
        }
        catch (Exception ex)
        {
            return ServiceResult<List<MoodDisplayModel>>.FailureResult($"Error retrieving moods: {ex.Message}");
        }
    }
}