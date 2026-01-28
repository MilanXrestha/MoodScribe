namespace Moodscribe.Entities;

public class Tag
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsPreDefined { get; set; }
    public int? UserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public User? User { get; set; }
    public ICollection<EntryTag> EntryTags { get; set; } = new List<EntryTag>();
}