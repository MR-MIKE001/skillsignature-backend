using Microsoft.EntityFrameworkCore;
using skillSignature.Domain.Entities;
using skillSignature.Domain.Enums;

namespace skillSignature.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<DeveloperProfile> DeveloperProfiles => Set<DeveloperProfile>();
    public DbSet<Project> Projects => Set<Project>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureUser(modelBuilder);
        ConfigureDeveloperProfile(modelBuilder);
        ConfigureProject(modelBuilder);
    }

    private static void ConfigureUser(ModelBuilder mb)
    {
        mb.Entity<User>(e =>
        {
            e.HasKey(u => u.Id);

            e.HasIndex(u => u.Email)
             .IsUnique();

            e.Property(u => u.Email)
             .HasMaxLength(255)
             .IsRequired();

            e.Property(u => u.FullName)
             .HasMaxLength(150)
             .IsRequired();

            e.Property(u => u.PasswordHash)
             .IsRequired();

            e.Property(u => u.Role)
             .HasConversion<string>()
             .HasDefaultValue(UserRole.Developer);

            e.Property(u => u.CreatedAt)
             .HasDefaultValueSql("GETUTCDATE()");
        });
    }

    private static void ConfigureDeveloperProfile(ModelBuilder mb)
    {
        mb.Entity<DeveloperProfile>(e =>
        {
            e.HasKey(p => p.Id);

            e.HasIndex(p => p.UserId)
             .IsUnique();

            e.Property(p => p.PrimarySkill)
             .HasMaxLength(100)
             .IsRequired();

            e.Property(p => p.Bio)
             .HasMaxLength(500);

            e.Property(p => p.VerificationStatus)
             .HasConversion<string>()
             .HasDefaultValue(VerificationStatus.Unverified);

            e.Property(p => p.UpdatedAt)
             .HasDefaultValueSql("GETUTCDATE()");

            e.HasOne(p => p.User)
             .WithOne(u => u.Profile)
             .HasForeignKey<DeveloperProfile>(p => p.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureProject(ModelBuilder mb)
    {
        mb.Entity<Project>(e =>
        {
            e.HasKey(p => p.Id);

            e.Property(p => p.Title)
             .HasMaxLength(100)
             .IsRequired();

            e.Property(p => p.GitHubUrl)
             .HasMaxLength(500)
             .IsRequired();

            e.Property(p => p.Status)
             .HasConversion<string>()
             .HasDefaultValue(ProjectStatus.Pending);

            e.Property(p => p.SubmittedAt)
             .HasDefaultValueSql("GETUTCDATE()");

            e.HasOne(p => p.Developer)
             .WithMany(u => u.Projects)
             .HasForeignKey(p => p.DeveloperId)
             .OnDelete(DeleteBehavior.Cascade);
        });
    }
}