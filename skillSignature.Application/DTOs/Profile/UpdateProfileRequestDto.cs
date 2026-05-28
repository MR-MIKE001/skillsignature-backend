namespace skillSignature.Application.DTOs.Profile
{
    public record UpdateProfileRequestDto(
     string Bio,
     string Location,
     string Country,
     string PrimarySkill,
     List<string> OtherSkills,
     string? GitHubLink,
     string? LinkedInLink,
     string? PortfolioUrl
 );

}
