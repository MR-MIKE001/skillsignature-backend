using skillSignature.Domain.Enums;
namespace skillSignature.Domain.Entities;

public class Project
{
    public int Id { get; set; }
    public int DeveloperId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string GitHubUrl { get; set; } = string.Empty;
    public string? LiveDemoUrl { get; set; }
    public string TechStack { get; set; } = string.Empty; // JSON
    public ProjectStatus Status { get; set; } = ProjectStatus.Pending;
    public string? RejectionReason { get; set; }
    public int? ReviewedByAdminId { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

    public User Developer { get; set; } = null!;
}
