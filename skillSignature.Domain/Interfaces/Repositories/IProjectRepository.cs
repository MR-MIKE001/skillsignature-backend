

using skillSignature.Domain.Entities;
using skillSignature.Domain.Enums;

namespace skillSignature.Domain.Interfaces.Repositories
{
    public interface IProjectRepository
    {
        Task<Project?> GetByIdAsync(int id);
        Task<IEnumerable<Project>> GetByDeveloperIdAsync(int developerId);
        Task<IEnumerable<Project>> GetAllAsync(ProjectStatus? status, int page, int limit);
        Task<Project> CreateAsync(Project project);
        Task UpdateAsync(Project project);
        Task<int> CountByDeveloperIdAsync(int developerId);
    }

}
