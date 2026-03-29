using AiInterview.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace AiInterview.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Interview> Interviews => Set<Interview>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Answer> Answers => Set<Answer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.Email).HasMaxLength(256).IsRequired();
            entity.Property(u => u.PasswordHash).HasMaxLength(512).IsRequired();
            entity.Property(u => u.Role).HasMaxLength(50).IsRequired();
            entity.Property(u => u.FirstName).HasMaxLength(100).IsRequired();
            entity.Property(u => u.LastName).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<Interview>(entity =>
        {
            entity.HasKey(i => i.Id);
            entity.Property(i => i.Role).HasMaxLength(100).IsRequired();
            entity.Property(i => i.Level).HasMaxLength(50).IsRequired();
            entity.HasOne(i => i.User)
                  .WithMany(u => u.Interviews)
                  .HasForeignKey(i => i.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Question>(entity =>
        {
            entity.HasKey(q => q.Id);
            entity.Property(q => q.QuestionText).IsRequired();
            entity.HasOne(q => q.Interview)
                  .WithMany(i => i.Questions)
                  .HasForeignKey(q => q.InterviewId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Answer>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.AnswerText).IsRequired();
            entity.Property(a => a.Feedback).IsRequired();
            entity.Property(a => a.Strengths).IsRequired();
            entity.Property(a => a.Weaknesses).IsRequired();
            entity.Property(a => a.Improvements).IsRequired();
            entity.HasOne(a => a.Question)
                  .WithOne(q => q.Answer)
                  .HasForeignKey<Answer>(a => a.QuestionId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
