using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using skillSignature.Application.Common;
using skillSignature.Application.Services;

namespace skillSignature.Api.Controllers
{
    [ApiController]
    [Route("api/directory")]
    public class DirectoryController : ControllerBase
    {
        private readonly ProfileService _profiles;
        public DirectoryController(ProfileService p) => _profiles = p;

        /// <summary>Browse all public developer profiles</summary>
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? skill,
            [FromQuery] string? country,
            [FromQuery] string? status,
            [FromQuery] int page = 1,
            [FromQuery] int limit = 20)
        {
            // Reuse ProfileService — it already knows how to filter
            var profiles = await _profiles.GetPublicDirectoryAsync(
                skill, country, status, page, Math.Min(limit, 50));
            return Ok(ApiResponse<object>.Ok(profiles));
        }

        /// <summary>Get a single public developer profile by user ID</summary>
        [HttpGet("{userId:int}")]
        public async Task<IActionResult> GetById(int userId)
        {
            var profile = await _profiles.GetProfileAsync(userId);
            return Ok(ApiResponse<object>.Ok(profile));
        }
    }

}
