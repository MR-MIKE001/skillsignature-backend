using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using skillSignature.Application.Common;
using skillSignature.Application.DTOs.Project;
using skillSignature.Application.Services;
using System.Security.Claims;

namespace skillSignature.Api.Controllers
{
    [ApiController]
    [Route("api/projects")]
    [Authorize]
    public class ProjectController : ControllerBase
    {
        private readonly ProjectService _projects;
        private readonly IValidator<CreateProjectRequestDto> _validator;

        public ProjectController(ProjectService p, IValidator<CreateProjectRequestDto> v)
        { _projects = p; _validator = v; }

        private int GetUserId() => int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException());

        /// <summary>Submit a new project for review</summary>
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateProjectRequestDto dto)
        {
            var v = await _validator.ValidateAsync(dto);
            if (!v.IsValid)
                return BadRequest(ApiResponse<object>.Fail("Validation failed",
                    v.Errors.Select(e => new { e.PropertyName, e.ErrorMessage })));

            var result = await _projects.CreateAsync(GetUserId(), dto);
            return StatusCode(201, ApiResponse<ProjectResponseDto>.Ok(result, "Project submitted."));
        }

        /// <summary>Get all projects for the logged-in developer</summary>
        [HttpGet("myprojects")]
        public async Task<IActionResult> MyProjects()
        {
            var results = await _projects.GetMyProjectsAsync(GetUserId());
            return Ok(ApiResponse<IEnumerable<ProjectResponseDto>>.Ok(results));
        }
    }

}
