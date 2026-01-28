// Models/AnalyticsData.cs
namespace Moodscribe.Models;

public class AnalyticsData
{
    public Dictionary<string, int> MoodDistribution { get; set; } = new();
    public Dictionary<string, int> CategoryDistribution { get; set; } = new();
    public string? MostFrequentMood { get; set; }
    public Dictionary<string, int> TagUsageCount { get; set; } = new();
    public Dictionary<DateTime, int> WordCountTrends { get; set; } = new();
    public double AverageWordCount { get; set; }
    public int TotalEntries { get; set; }
}