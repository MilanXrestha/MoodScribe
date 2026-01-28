namespace Moodscribe.Models;

public class JournalSearchFilter
{
    public string? SearchText { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public List<int>? MoodIds { get; set; }
    public List<int>? TagIds { get; set; }
    public string? Category { get; set; }
}