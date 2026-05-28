namespace skillSignature.Application.DTOs.Project
{
    public record CreateProjectRequestDto(
    string Title,
    string Description,
    string GitHubUrl,
    string? LiveDemoUrl,
    List<string> TechStack
);

}
