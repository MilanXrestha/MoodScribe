using System.ComponentModel.DataAnnotations;

namespace Moodscribe.Models;

public class JournalEntryViewModel
{
    [Required(ErrorMessage = "Title is required")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Title must be 1-200 characters")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Content is required")]
    [MinLength(10, ErrorMessage = "Content must be at least 10 characters")]
    public string Content { get; set; } = string.Empty;

    public bool IsMarkdown { get; set; } = true;

    [Required(ErrorMessage = "Please select your primary mood")]
    public int PrimaryMoodId { get; set; }

    public int? SecondaryMood1Id { get; set; }
    public int? SecondaryMood2Id { get; set; }

    [StringLength(100)]
    public string? Category { get; set; }

    public List<int> SelectedTagIds { get; set; } = new();
    public string? NewCustomTags { get; set; }
}