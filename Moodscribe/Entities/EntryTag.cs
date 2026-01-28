namespace Moodscribe.Entities;

public class EntryTag
{
    public int JournalEntryId { get; set; }
    public int TagId { get; set; }
    
    public JournalEntry JournalEntry { get; set; } = null!;
    public Tag Tag { get; set; } = null!;
}