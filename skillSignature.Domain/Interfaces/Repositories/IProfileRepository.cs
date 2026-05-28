
using skillSignature.Domain.Entities;
namespace skillSignature.Domain.Interfaces.Repositories
{
    public interface IProfileRepository
    {
        Task<DeveloperProfile?> GetByUserIdAsync(int userId);
        Task<DeveloperProfile> CreateAsync(DeveloperProfile profile);
        Task UpdateAsync(DeveloperProfile profile);
        Task<IEnumerable<DeveloperProfile>> GetAllAsync(
             string? skill, string? country, string? status, int page, int limit);
        Task<int> CountAsync(string? skill, string? country, string? status);
    }

}
