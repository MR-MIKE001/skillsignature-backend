using skillSignature.Application.DTOs.Profile;
using skillSignature.Application.DTOs.Profile;
using skillSignature.Domain.Interfaces.Repositories;
using skillSignature.Domain.Interfaces.Services;
using skillSignature.Domain.Exceptions;
using System.Text.Json;

namespace skillSignature.Application.Services
{
    public class ProfileService
    {
        private readonly IProfileRepository _profiles;
        private readonly IUserRepository _users;
        private readonly IProjectRepository _projects;
        private readonly IBlobService _blob;

        public ProfileService(IProfileRepository profiles, IUserRepository users,
                              IProjectRepository projects, IBlobService blob)
        {
            _profiles = profiles; _users = users;
            _projects = projects; _blob = blob;
        }

        public async Task<ProfileResponseDto> GetProfileAsync(int userId)
        {
            var user = await _users.GetByIdAsync(userId)
                          ?? throw new NotFoundException("User", userId);
            var profile = await _profiles.GetByUserIdAsync(userId)
                          ?? throw new NotFoundException("Profile", userId);
            var count = await _projects.CountByDeveloperIdAsync(userId);

            var skills = string.IsNullOrWhiteSpace(profile.OtherSkills)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(profile.OtherSkills)!;

            return new ProfileResponseDto(
                user.Id, user.FullName, user.Email,
                profile.Bio, profile.Location, profile.Country,
                profile.PrimarySkill, skills,
                profile.GitHubLink, profile.LinkedInLink, profile.PortfolioUrl,
                profile.ProfilePhotoUrl,
                profile.VerificationStatus.ToString(),
                count);
        }

        public async Task<ProfileResponseDto> UpdateProfileAsync(int userId,
                                                                  UpdateProfileRequestDto dto)
        {
            var profile = await _profiles.GetByUserIdAsync(userId)
                          ?? throw new NotFoundException("Profile", userId);

            profile.Bio = dto.Bio;
            profile.Location = dto.Location;
            profile.Country = dto.Country;
            profile.PrimarySkill = dto.PrimarySkill;
            profile.OtherSkills = JsonSerializer.Serialize(dto.OtherSkills);
            profile.GitHubLink = dto.GitHubLink;
            profile.LinkedInLink = dto.LinkedInLink;
            profile.PortfolioUrl = dto.PortfolioUrl;
            profile.UpdatedAt = DateTime.UtcNow;

            await _profiles.UpdateAsync(profile);
            return await GetProfileAsync(userId);
        }

        public async Task<string> UploadPhotoAsync(
    int userId, Stream fileStream, string fileName, string contentType)
        {
            var profile = await _profiles.GetByUserIdAsync(userId)
                          ?? throw new NotFoundException("Profile", userId);

            var extension = Path.GetExtension(fileName);
            if (string.IsNullOrWhiteSpace(extension))
                throw new ArgumentException("File must have a valid extension e.g. .jpg or .png");

            var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            if (!allowed.Contains(extension.ToLower()))
                throw new ArgumentException(
                    $"File type '{extension}' is not allowed. Use jpg, png, or webp.");

            // ✅ Flat blob name — no slashes
            var blobName = $"{userId}-{Guid.NewGuid()}{extension.ToLower()}";

            string url;
            try
            {
                url = await _blob.UploadAsync(fileStream, blobName, contentType);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Photo upload failed. Please try again.", ex);
            }

            if (!string.IsNullOrWhiteSpace(profile.ProfilePhotoUrl))
            {
                try { await _blob.DeleteAsync(profile.ProfilePhotoUrl); }
                catch { }
            }

            profile.ProfilePhotoUrl = url;
            profile.UpdatedAt = DateTime.UtcNow;
            await _profiles.UpdateAsync(profile);

            return url;
        }

        // ── Public developer directory ─────────────────────────────────────────
        /// <summary>
        /// Returns paginated, filterable list of developer profiles.
        /// Called by DirectoryController with flat query params — no DTO wrapper.
        /// </summary>
        public async Task<IReadOnlyList<PublicProfileSummaryDto>> GetPublicDirectoryAsync(
            string? skill = null,
            string? country = null,
            string? status = null,
            int page = 1,
            int pageSize = 20)
        {
            var profiles = await _profiles.GetAllAsync(
                skill: skill,
                country: country,
                status: status,
                page: page,
                limit: pageSize);

            var result = new List<PublicProfileSummaryDto>();

            foreach (var profile in profiles)
            {
                var user = await _users.GetByIdAsync(profile.UserId);
                var projectCount = await _projects.CountByDeveloperIdAsync(profile.UserId);

                if (user is null || !user.IsActive) continue;

                var skills = DeserializeSkills(profile.OtherSkills);

                result.Add(new PublicProfileSummaryDto(
                    UserId: user.Id,
                    FullName: user.FullName,
                    PrimarySkill: profile.PrimarySkill,
                    OtherSkills: skills,
                    Country: profile.Country,
                    Location: profile.Location,
                    Bio: profile.Bio,
                    ProfilePhotoUrl: profile.ProfilePhotoUrl,
                    GitHubLink: profile.GitHubLink,
                    LinkedInLink: profile.LinkedInLink,
                    PortfolioUrl: profile.PortfolioUrl,
                    VerificationStatus: profile.VerificationStatus.ToString(),
                    ProjectCount: projectCount));
            }

            return result;
        }

        // ── Private helpers ────────────────────────────────────────────────────
        private static List<string> DeserializeSkills(string? json) =>
            string.IsNullOrWhiteSpace(json)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
    }

}






