// Services/AnalyticsService.cs
using Microsoft.EntityFrameworkCore;
using Moodscribe.Common;
using Moodscribe.Data;
using Moodscribe.Entities;
using Moodscribe.Models;

namespace Moodscribe.Services;

public class AnalyticsService : IAnalyticsService
{
    private readonly AppDbContext _context;

    public AnalyticsService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResult<AnalyticsData>> GetAnalyticsAsync(int userId, DateTime? startDate = null, DateTime? endDate = null)
    {
        try
        {
            var query = _context.JournalEntries
                .Include(e => e.PrimaryMood)
                .Include(e => e.EntryTags)
                    .ThenInclude(et => et.Tag)
                .Where(e => e.UserId == userId);

            if (startDate.HasValue)
            {
                query = query.Where(e => e.EntryDate >= startDate.Value.Date);
            }

            if (endDate.HasValue)
            {
                query = query.Where(e => e.EntryDate <= endDate.Value.Date);
            }

            var entries = await query.ToListAsync();

            var analytics = new AnalyticsData
            {
                TotalEntries = entries.Count
            };

            if (!entries.Any())
            {
                return ServiceResult<AnalyticsData>.SuccessResult(analytics);
            }

            // Mood Distribution by Category
            var moodCategories = entries.GroupBy(e => e.PrimaryMood.Category.ToString())
                .ToDictionary(g => g.Key, g => g.Count());
            analytics.MoodDistribution = moodCategories;

            // Most Frequent Mood
            var mostFrequent = entries.GroupBy(e => e.PrimaryMood.Name)
                .OrderByDescending(g => g.Count())
                .FirstOrDefault();
            analytics.MostFrequentMood = mostFrequent?.Key;

            // Category Distribution
            var categories = entries.Where(e => !string.IsNullOrEmpty(e.Category))
                .GroupBy(e => e.Category!)
                .ToDictionary(g => g.Key, g => g.Count());
            analytics.CategoryDistribution = categories;

            // Tag Usage Count
            var tagUsage = entries.SelectMany(e => e.EntryTags)
                .GroupBy(et => et.Tag.Name)
                .ToDictionary(g => g.Key, g => g.Count());
            analytics.TagUsageCount = tagUsage;

            // Word Count Trends
            var wordCountTrends = entries
                .GroupBy(e => e.EntryDate.Date)
                .ToDictionary(g => g.Key, g => g.Sum(e => e.WordCount));
            analytics.WordCountTrends = wordCountTrends;

            // Average Word Count
            analytics.AverageWordCount = entries.Average(e => e.WordCount);

            return ServiceResult<AnalyticsData>.SuccessResult(analytics);
        }
        catch (Exception ex)
        {
            return ServiceResult<AnalyticsData>.FailureResult($"Error generating analytics: {ex.Message}");
        }
    }
}