using Microsoft.EntityFrameworkCore;
using Moodscribe.Entities;

namespace Moodscribe.Data;

public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<JournalEntry> JournalEntries { get; set; } = null!;
    public DbSet<Mood> Moods { get; set; } = null!;
    public DbSet<Tag> Tags { get; set; } = null!;
    public DbSet<EntryTag> EntryTags { get; set; } = null!;
    public DbSet<UserStreak> UserStreaks { get; set; } = null!;

    private readonly string _dbPath;

    public AppDbContext()
    {
        var folder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        _dbPath = Path.Combine(folder, "moodscribe.db");
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite($"Data Source={_dbPath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User Configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Username).IsRequired().HasMaxLength(30);
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.Salt).IsRequired();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("datetime('now')");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
        });

        // JournalEntry Configuration
        modelBuilder.Entity<JournalEntry>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.Content).IsRequired();
            entity.Property(e => e.IsMarkdown).HasDefaultValue(true);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("datetime('now')");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("datetime('now')");
            
            entity.HasIndex(e => new { e.UserId, e.EntryDate }).IsUnique();
            
            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasOne(e => e.PrimaryMood)
                .WithMany()
                .HasForeignKey(e => e.PrimaryMoodId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasOne(e => e.SecondaryMood1)
                .WithMany()
                .HasForeignKey(e => e.SecondaryMood1Id)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasOne(e => e.SecondaryMood2)
                .WithMany()
                .HasForeignKey(e => e.SecondaryMood2Id)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Mood Configuration
        modelBuilder.Entity<Mood>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Emoji).HasMaxLength(10);
            
            SeedMoods(entity);
        });

        // Tag Configuration
        modelBuilder.Entity<Tag>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            entity.Property(e => e.IsPreDefined).HasDefaultValue(false);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("datetime('now')");
            
            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            
            SeedTags(entity);
        });

        // EntryTag Configuration
        modelBuilder.Entity<EntryTag>(entity =>
        {
            entity.HasKey(e => new { e.JournalEntryId, e.TagId });
            
            entity.HasOne(e => e.JournalEntry)
                .WithMany(j => j.EntryTags)
                .HasForeignKey(e => e.JournalEntryId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasOne(e => e.Tag)
                .WithMany(t => t.EntryTags)
                .HasForeignKey(e => e.TagId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // UserStreak Configuration
        modelBuilder.Entity<UserStreak>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.UserId).IsUnique();
            
            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private void SeedMoods(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Mood> entity)
    {
        entity.HasData(
            // Positive
            new Mood { Id = 1, Name = "Happy", Category = MoodCategory.Positive, Emoji = "😊", SortOrder = 1 },
            new Mood { Id = 2, Name = "Excited", Category = MoodCategory.Positive, Emoji = "🤩", SortOrder = 2 },
            new Mood { Id = 3, Name = "Relaxed", Category = MoodCategory.Positive, Emoji = "😌", SortOrder = 3 },
            new Mood { Id = 4, Name = "Grateful", Category = MoodCategory.Positive, Emoji = "🙏", SortOrder = 4 },
            new Mood { Id = 5, Name = "Confident", Category = MoodCategory.Positive, Emoji = "😎", SortOrder = 5 },
            
            // Neutral
            new Mood { Id = 6, Name = "Calm", Category = MoodCategory.Neutral, Emoji = "😐", SortOrder = 6 },
            new Mood { Id = 7, Name = "Thoughtful", Category = MoodCategory.Neutral, Emoji = "🤔", SortOrder = 7 },
            new Mood { Id = 8, Name = "Curious", Category = MoodCategory.Neutral, Emoji = "🧐", SortOrder = 8 },
            new Mood { Id = 9, Name = "Nostalgic", Category = MoodCategory.Neutral, Emoji = "😶", SortOrder = 9 },
            new Mood { Id = 10, Name = "Bored", Category = MoodCategory.Neutral, Emoji = "😑", SortOrder = 10 },
            
            // Negative
            new Mood { Id = 11, Name = "Sad", Category = MoodCategory.Negative, Emoji = "😢", SortOrder = 11 },
            new Mood { Id = 12, Name = "Angry", Category = MoodCategory.Negative, Emoji = "😠", SortOrder = 12 },
            new Mood { Id = 13, Name = "Stressed", Category = MoodCategory.Negative, Emoji = "😰", SortOrder = 13 },
            new Mood { Id = 14, Name = "Lonely", Category = MoodCategory.Negative, Emoji = "😔", SortOrder = 14 },
            new Mood { Id = 15, Name = "Anxious", Category = MoodCategory.Negative, Emoji = "😟", SortOrder = 15 }
        );
    }

    private void SeedTags(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Tag> entity)
    {
        entity.HasData(
            new Tag { Id = 1, Name = "Work", IsPreDefined = true },
            new Tag { Id = 2, Name = "Career", IsPreDefined = true },
            new Tag { Id = 3, Name = "Studies", IsPreDefined = true },
            new Tag { Id = 4, Name = "Family", IsPreDefined = true },
            new Tag { Id = 5, Name = "Friends", IsPreDefined = true },
            new Tag { Id = 6, Name = "Relationships", IsPreDefined = true },
            new Tag { Id = 7, Name = "Health", IsPreDefined = true },
            new Tag { Id = 8, Name = "Fitness", IsPreDefined = true },
            new Tag { Id = 9, Name = "Personal Growth", IsPreDefined = true },
            new Tag { Id = 10, Name = "Self-care", IsPreDefined = true },
            new Tag { Id = 11, Name = "Hobbies", IsPreDefined = true },
            new Tag { Id = 12, Name = "Travel", IsPreDefined = true },
            new Tag { Id = 13, Name = "Nature", IsPreDefined = true },
            new Tag { Id = 14, Name = "Finance", IsPreDefined = true },
            new Tag { Id = 15, Name = "Spirituality", IsPreDefined = true },
            new Tag { Id = 16, Name = "Birthday", IsPreDefined = true },
            new Tag { Id = 17, Name = "Holiday", IsPreDefined = true },
            new Tag { Id = 18, Name = "Vacation", IsPreDefined = true },
            new Tag { Id = 19, Name = "Celebration", IsPreDefined = true },
            new Tag { Id = 20, Name = "Exercise", IsPreDefined = true },
            new Tag { Id = 21, Name = "Reading", IsPreDefined = true },
            new Tag { Id = 22, Name = "Writing", IsPreDefined = true },
            new Tag { Id = 23, Name = "Cooking", IsPreDefined = true },
            new Tag { Id = 24, Name = "Meditation", IsPreDefined = true },
            new Tag { Id = 25, Name = "Yoga", IsPreDefined = true },
            new Tag { Id = 26, Name = "Music", IsPreDefined = true },
            new Tag { Id = 27, Name = "Shopping", IsPreDefined = true },
            new Tag { Id = 28, Name = "Parenting", IsPreDefined = true },
            new Tag { Id = 29, Name = "Projects", IsPreDefined = true },
            new Tag { Id = 30, Name = "Planning", IsPreDefined = true },
            new Tag { Id = 31, Name = "Reflection", IsPreDefined = true }
        );
    }
}