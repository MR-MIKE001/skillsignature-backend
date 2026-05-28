using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using skillSignature.Application.Common;
using skillSignature.Application.DTOs.Admin;
using skillSignature.Application.Services;
using System.Security.Claims;

namespace skillSignature.Api.Controllers
{
    [ApiController]
    [Route("api/admin")]
    [Authorize(Roles = "Admin")]  // Only users with Role = Admin can reach any endpoint here
    public class AdminController : ControllerBase
    {
        private readonly AdminService _admin;
        public AdminController(AdminService admin) => _admin = admin;

        private int GetAdminId() => int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException());

        [HttpGet("developers")]
        public async Task<IActionResult> GetDevelopers()
        {
            var result = await _admin.GetDevelopersAsync();
            return Ok(ApiResponse<object>.Ok(result));
        }

        [HttpPut("developers/{userId:int}/verify")]
        public async Task<IActionResult> VerifyDeveloper(
            int userId, [FromBody] AdminVerifyDeveloperDto dto)
        {
            await _admin.VerifyDeveloperAsync(userId, dto);
            return Ok(ApiResponse<object>.Ok(null, "Verification status updated."));
        }

        [HttpPut("developers/{userId:int}/status")]
        public async Task<IActionResult> UpdateStatus(
            int userId, [FromBody] AdminUpdateStatusDto dto)
        {
            await _admin.UpdateUserStatusAsync(userId, dto);
            return Ok(ApiResponse<object>.Ok(null, "Account status updated."));
        }

        [HttpGet("projects")]
        public async Task<IActionResult> GetProjects([FromQuery] string? status)
        {
            var result = await _admin.GetAllProjectsAsync(status);
            return Ok(ApiResponse<object>.Ok(result));
        }

        [HttpPut("projects/{projectId:int}/review")]
        public async Task<IActionResult> ReviewProject(
            int projectId, [FromBody] AdminProjectReviewDto dto)
        {
            await _admin.ReviewProjectAsync(projectId, GetAdminId(), dto);
            return Ok(ApiResponse<object>.Ok(null, "Project review saved."));
        }
    }

}
