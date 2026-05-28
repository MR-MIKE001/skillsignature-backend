using Microsoft.EntityFrameworkCore;
using skillSignature.Domain.Interfaces.Repositories;
using skillSignature.Domain.Entities;
using skillSignature.Domain.Enums;
using skillSignature.Infrastructure.Data;

namespace skillSignature.Infrastructure.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly AppDbContext _db;
        public ProjectRepository(AppDbContext db) => _db = db;

        public async Task<Project?> GetByIdAsync(int id)
            => await _db.Projects.Include(p => p.Developer)
                                 .FirstOrDefaultAsync(p => p.Id == id);

        public async Task<IEnumerable<Project>> GetByDeveloperIdAsync(int developerId)
            => await _db.Projects.Where(p => p.DeveloperId == developerId)
                                 .OrderByDescending(p => p.SubmittedAt)
                                 .ToListAsync();

        public async Task<IEnumerable<Project>> GetAllAsync(
            ProjectStatus? status, int page, int limit)
        {
            var q = _db.Projects.Include(p => p.Developer).AsQueryable();
            if (status.HasValue) q = q.Where(p => p.Status == status.Value);
            return await q.OrderByDescending(p => p.SubmittedAt)
                          .Skip((page - 1) * limit).Take(limit).ToListAsync();
        }

        public async Task<Project> CreateAsync(Project project)
        {
            _db.Projects.Add(project);
            await _db.SaveChangesAsync();
            return project;
        }

        public async Task UpdateAsync(Project project)
        {
            _db.Projects.Update(project);
            await _db.SaveChangesAsync();
        }

        public async Task<int> CountByDeveloperIdAsync(int developerId)
            => await _db.Projects.CountAsync(p => p.DeveloperId == developerId);
    }

}
