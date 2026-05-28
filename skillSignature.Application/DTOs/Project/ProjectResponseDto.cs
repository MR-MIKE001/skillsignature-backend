namespace skillSignature.Application.DTOs.Project
{
    public record ProjectResponseDto(
     int Id,
     string Title,
     string Description,
     string GitHubUrl,
     string? LiveDemoUrl,
     List<string> TechStack,
     string Status,
     string? RejectionReason,
     DateTime SubmittedAt
 );

}
