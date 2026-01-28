namespace Moodscribe.Models;

public class JournalEntryDisplayModel
{
    public int Id { get; set; }
    public DateTime EntryDate { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string ContentPreview { get; set; } = string.Empty;
    public bool IsMarkdown { get; set; }
    public int WordCount { get; set; }
    public string? Category { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    public MoodDisplayModel PrimaryMood { get; set; } = null!;
    public MoodDisplayModel? SecondaryMood1 { get; set; }
    public MoodDisplayModel? SecondaryMood2 { get; set; }
    
    public List<TagDisplayModel> Tags { get; set; } = new();
}