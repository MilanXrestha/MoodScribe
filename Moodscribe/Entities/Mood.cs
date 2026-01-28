namespace Moodscribe.Entities;

public class Mood
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public MoodCategory Category { get; set; }
    public string Emoji { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}

public enum MoodCategory
{
    Positive,
    Neutral,
    Negative
}