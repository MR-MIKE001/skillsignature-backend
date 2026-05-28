using skillSignature    .Domain.Enums;
namespace skillSignature.Domain.Entities;

public class DeveloperProfile
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Bio { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string PrimarySkill { get; set; } = string.Empty;
    public string OtherSkills { get; set; } = string.Empty; // JSON
    public string? GitHubLink { get; set; }
    public string? LinkedInLink { get; set; }
    public string? PortfolioUrl { get; set; }
    public string? ProfilePhotoUrl { get; set; }
    public VerificationStatus VerificationStatus { get; set; } = VerificationStatus.Unverified;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
}
