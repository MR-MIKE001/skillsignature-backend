using Microsoft.EntityFrameworkCore;
using skillSignature.Domain.Interfaces.Repositories;
using skillSignature.Domain.Entities;
using skillSignature.Domain.Enums;
using skillSignature.Infrastructure.Data;

namespace skillSignature.Infrastructure.Repositories
{
    public class ProfileRepository : IProfileRepository
    {
        private readonly AppDbContext _db;
        public ProfileRepository(AppDbContext db) => _db = db;

        public async Task<DeveloperProfile?> GetByUserIdAsync(int userId)
            => await _db.DeveloperProfiles.Include(p => p.User)
                                           .FirstOrDefaultAsync(p => p.UserId == userId);

        public async Task<DeveloperProfile> CreateAsync(DeveloperProfile profile)
        {
            _db.DeveloperProfiles.Add(profile);
            await _db.SaveChangesAsync();
            return profile;
        }

        public async Task UpdateAsync(DeveloperProfile profile)
        {
            _db.DeveloperProfiles.Update(profile);
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<DeveloperProfile>> GetAllAsync(
            string? skill, string? country, string? status, int page, int limit)
        {
            var q = _db.DeveloperProfiles.Include(p => p.User)
                                          .Where(p => p.User.IsActive).AsQueryable();
            if (!string.IsNullOrEmpty(skill))
                q = q.Where(p => p.PrimarySkill.ToLower().Contains(skill.ToLower()));
            if (!string.IsNullOrEmpty(country))
                q = q.Where(p => p.Country.ToLower() == country.ToLower());
            if (!string.IsNullOrEmpty(status))
            {
                var vs = Enum.Parse<VerificationStatus>(status, ignoreCase: true);
                q = q.Where(p => p.VerificationStatus == vs);
            }
            return await q.Skip((page - 1) * limit).Take(limit).ToListAsync();
        }

        public async Task<int> CountAsync(string? skill, string? country, string? status)
            => await _db.DeveloperProfiles.CountAsync();

      

        
    }

}
