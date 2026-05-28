using skillSignature.Application.DTOs.Admin;
using skillSignature.Application.DTOs.Project;
using skillSignature.Domain.Interfaces.Repositories;
using skillSignature.Domain.Enums;
using skillSignature.Domain.Exceptions;

namespace skillSignature.Application.Services
{
    public class AdminService
    {
        private readonly IUserRepository _users;
        private readonly IProfileRepository _profiles;
        private readonly IProjectRepository _projects;

        public AdminService(IUserRepository u, IProfileRepository p, IProjectRepository pr)
        { _users = u; _profiles = p; _projects = pr; }

        public async Task<IEnumerable<DeveloperListItemDto>> GetDevelopersAsync()
        {
            var profiles = await _profiles.GetAllAsync(null, null, null, 1, 100);
            var result = new List<DeveloperListItemDto>();
            foreach (var p in profiles)
            {
                var user = await _users.GetByIdAsync(p.UserId);
                if (user is null) continue;
                result.Add(new DeveloperListItemDto(
                    user.Id, user.FullName, user.Email,
                    p.PrimarySkill, p.VerificationStatus.ToString(),
                    user.IsActive, user.CreatedAt, p.ProfilePhotoUrl));
            }
            return result;
        }

        public async Task VerifyDeveloperAsync(int userId, AdminVerifyDeveloperDto dto)
        {
            var profile = await _profiles.GetByUserIdAsync(userId)
                          ?? throw new NotFoundException("Profile", userId);
            profile.VerificationStatus = Enum.Parse<VerificationStatus>(
                dto.VerificationStatus, ignoreCase: true);
            await _profiles.UpdateAsync(profile);
        }

        public async Task UpdateUserStatusAsync(int userId, AdminUpdateStatusDto dto)
        {
            var user = await _users.GetByIdAsync(userId)
                       ?? throw new NotFoundException("User", userId);
            user.IsActive = dto.IsActive;
            await _users.UpdateAsync(user);
        }

        public async Task ReviewProjectAsync(int projectId, int adminId,
                                              AdminProjectReviewDto dto)
        {
            var project = await _projects.GetByIdAsync(projectId)
                          ?? throw new NotFoundException("Project", projectId);

            project.Status = Enum.Parse<ProjectStatus>(dto.Status, ignoreCase: true);
            project.RejectionReason = dto.RejectionReason;
            project.ReviewedByAdminId = adminId;
            project.ReviewedAt = DateTime.UtcNow;
            await _projects.UpdateAsync(project);
        }

        public async Task<IEnumerable<ProjectResponseDto>> GetAllProjectsAsync(string? status)
        {
            ProjectStatus? s = status is null ? null
                : Enum.Parse<ProjectStatus>(status, ignoreCase: true);
            var projects = await _projects.GetAllAsync(s, 1, 100);
            return projects.Select(p => new ProjectResponseDto(
                p.Id, p.Title, p.Description, p.GitHubUrl, p.LiveDemoUrl,
                new List<string>(), p.Status.ToString(), p.RejectionReason, p.SubmittedAt));
        }
    }

}
