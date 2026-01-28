namespace Moodscribe.Models;

public class StreakInfo
{
    public int CurrentStreak { get; set; }
    public int LongestStreak { get; set; }
    public DateTime? LastEntryDate { get; set; }
    public int TotalEntries { get; set; }
    public List<DateTime> MissedDates { get; set; } = new();
}