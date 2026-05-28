namespace skillSignature.Application.DTOs.Profile;

public record PublicProfileSummaryDto(
    int UserId,
    string FullName,
    string? PrimarySkill,
    List<string> OtherSkills,
    string? Country,
    string? Location,
    string? Bio,
    string? ProfilePhotoUrl,
    string? GitHubLink,
    string? LinkedInLink,
    string? PortfolioUrl,
    string VerificationStatus,
    int ProjectCount
);
