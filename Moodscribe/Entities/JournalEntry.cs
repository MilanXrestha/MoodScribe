namespace Moodscribe.Entities;

public class JournalEntry
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public DateTime EntryDate { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public bool IsMarkdown { get; set; } = true;
    public int PrimaryMoodId { get; set; }
    public int? SecondaryMood1Id { get; set; }
    public int? SecondaryMood2Id { get; set; }
    public string? Category { get; set; }
    public int WordCount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    public User User { get; set; } = null!;
    public Mood PrimaryMood { get; set; } = null!;
    public Mood? SecondaryMood1 { get; set; }
    public Mood? SecondaryMood2 { get; set; }
    public ICollection<EntryTag> EntryTags { get; set; } = new List<EntryTag>();
}