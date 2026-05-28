namespace skillSignature.Application.DTOs.Profile
{
    public record ProfileResponseDto(
     int UserId,
     string FullName,
     string Email,
     string Bio,
     string Location,
     string Country,
     string PrimarySkill,
     List<string> OtherSkills,
     string? GitHubLink,
     string? LinkedInLink,
     string? PortfolioUrl,
     string? ProfilePhotoUrl,
     string VerificationStatus,
     int ProjectCount
 );

}
