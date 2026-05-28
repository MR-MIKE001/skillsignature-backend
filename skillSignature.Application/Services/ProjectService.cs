using skillSignature.Application.DTOs.Project;
using skillSignature.Domain.Interfaces.Repositories;
using skillSignature.Domain.Entities;
using skillSignature.Domain.Enums;
using System.Text.Json;

namespace skillSignature.Application.Services
{
    public class ProjectService
    {
        private readonly IProjectRepository _projects;

        public ProjectService(IProjectRepository projects) => _projects = projects;

        public async Task<ProjectResponseDto> CreateAsync(int developerId,
                                                           CreateProjectRequestDto dto)
        {
            var project = new skillSignature.Domain.Entities.Project
            {
                DeveloperId = developerId,
                Title = dto.Title.Trim(),
                Description = dto.Description.Trim(),
                GitHubUrl = dto.GitHubUrl.Trim(),
                LiveDemoUrl = dto.LiveDemoUrl?.Trim(),
                TechStack = JsonSerializer.Serialize(dto.TechStack),
                Status = ProjectStatus.Pending,
            };
            await _projects.CreateAsync(project);
            return MapToDto(project);
        }

        public async Task<IEnumerable<ProjectResponseDto>> GetMyProjectsAsync(int developerId)
        {
            var projects = await _projects.GetByDeveloperIdAsync(developerId);
            return projects.Select(MapToDto);
        }

        private static ProjectResponseDto MapToDto(Project p)
        {
            var stack = string.IsNullOrWhiteSpace(p.TechStack)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(p.TechStack)!;
            return new ProjectResponseDto(p.Id, p.Title, p.Description,
                p.GitHubUrl, p.LiveDemoUrl, stack, p.Status.ToString(),
                p.RejectionReason, p.SubmittedAt);
        }
    }

}
