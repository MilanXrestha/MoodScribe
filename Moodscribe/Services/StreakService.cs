// Services/StreakService.cs
using Microsoft.EntityFrameworkCore;
using Moodscribe.Common;
using Moodscribe.Data;
using Moodscribe.Entities;
using Moodscribe.Models;

namespace Moodscribe.Services;

public class StreakService : IStreakService
{
    private readonly AppDbContext _context;

    public StreakService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResult<StreakInfo>> GetStreakInfoAsync(int userId)
    {
        try
        {
            var streak = await _context.UserStreaks
                .FirstOrDefaultAsync(s => s.UserId == userId);

            if (streak == null)
            {
                streak = new UserStreak
                {
                    UserId = userId,
                    CurrentStreak = 0,
                    LongestStreak = 0,
                    LastEntryDate = null
                };
                _context.UserStreaks.Add(streak);
                await _context.SaveChangesAsync();
            }

            var totalEntries = await _context.JournalEntries
                .CountAsync(e => e.UserId == userId);

            var allEntryDates = await _context.JournalEntries
                .Where(e => e.UserId == userId)
                .Select(e => e.EntryDate.Date)
                .OrderBy(d => d)
                .ToListAsync();

            var missedDates = GetMissedDates(allEntryDates);

            var streakInfo = new StreakInfo
            {
                CurrentStreak = streak.CurrentStreak,
                LongestStreak = streak.LongestStreak,
                LastEntryDate = streak.LastEntryDate,
                TotalEntries = totalEntries,
                MissedDates = missedDates
            };

            return ServiceResult<StreakInfo>.SuccessResult(streakInfo);
        }
        catch (Exception ex)
        {
            return ServiceResult<StreakInfo>.FailureResult($"Error retrieving streak: {ex.Message}");
        }
    }

    public async Task UpdateStreakAsync(int userId, DateTime entryDate)
    {
        var streak = await _context.UserStreaks
            .FirstOrDefaultAsync(s => s.UserId == userId);

        if (streak == null)
        {
            streak = new UserStreak
            {
                UserId = userId,
                CurrentStreak = 1,
                LongestStreak = 1,
                LastEntryDate = entryDate.Date,
                UpdatedAt = DateTime.UtcNow
            };
            _context.UserStreaks.Add(streak);
        }
        else
        {
            if (streak.LastEntryDate.HasValue)
            {
                var daysDiff = (entryDate.Date - streak.LastEntryDate.Value.Date).Days;

                if (daysDiff == 1)
                {
                    // Consecutive day
                    streak.CurrentStreak++;
                }
                else if (daysDiff > 1)
                {
                    // Streak broken
                    streak.CurrentStreak = 1;
                }
                // If daysDiff == 0, it's the same day (update scenario)
            }
            else
            {
                streak.CurrentStreak = 1;
            }

            streak.LastEntryDate = entryDate.Date;
            streak.LongestStreak = Math.Max(streak.LongestStreak, streak.CurrentStreak);
            streak.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
    }

    public async Task RecalculateStreakAsync(int userId)
    {
        var entries = await _context.JournalEntries
            .Where(e => e.UserId == userId)
            .OrderByDescending(e => e.EntryDate)
            .Select(e => e.EntryDate.Date)
            .ToListAsync();

        var streak = await _context.UserStreaks
            .FirstOrDefaultAsync(s => s.UserId == userId);

        if (streak == null)
        {
            streak = new UserStreak { UserId = userId };
            _context.UserStreaks.Add(streak);
        }

        if (!entries.Any())
        {
            streak.CurrentStreak = 0;
            streak.LongestStreak = 0;
            streak.LastEntryDate = null;
        }
        else
        {
            var currentStreak = 1;
            var longestStreak = 1;
            var lastDate = entries[0];

            for (int i = 1; i < entries.Count; i++)
            {
                var daysDiff = (entries[i - 1] - entries[i]).Days;

                if (daysDiff == 1)
                {
                    currentStreak++;
                    longestStreak = Math.Max(longestStreak, currentStreak);
                }
                else if (daysDiff > 1)
                {
                    currentStreak = 1;
                }
            }

            // Check if current streak is still valid
            var todayDiff = (DateTime.Today - lastDate).Days;
            if (todayDiff > 1)
            {
                currentStreak = 0;
            }

            streak.CurrentStreak = currentStreak;
            streak.LongestStreak = longestStreak;
            streak.LastEntryDate = lastDate;
        }

        streak.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
    }

    private List<DateTime> GetMissedDates(List<DateTime> entryDates)
    {
        if (!entryDates.Any())
            return new List<DateTime>();

        var missedDates = new List<DateTime>();
        var firstDate = entryDates.First();
        var lastDate = entryDates.Last();

        for (var date = firstDate; date <= lastDate; date = date.AddDays(1))
        {
            if (!entryDates.Contains(date))
            {
                missedDates.Add(date);
            }
        }

        return missedDates;
    }
}