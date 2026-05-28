using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using skillSignature.Application.Common;
using skillSignature.Application.DTOs.Profile;
using skillSignature.Application.Services;
using System.Security.Claims;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using skillSignature.Application.Services;

namespace skillSignature.Api.Controllers;

[ApiController]
[Route("api/profile")]
[Authorize]  // Requires valid JWT on all endpoints in this controller
public class ProfileController : ControllerBase
{
    private readonly ProfileService _profiles;
    public ProfileController(ProfileService profiles) => _profiles = profiles;

    private int GetUserId() => int.Parse(
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException());

    /// <summary>Get the logged-in developer's profile</summary>
    [HttpGet]
    public async Task<IActionResult> GetProfile()
    {
        var profile = await _profiles.GetProfileAsync(GetUserId());
        return Ok(ApiResponse<ProfileResponseDto>.Ok(profile));
    }

    /// <summary>Update bio, skills, links, location</summary>
    [HttpPut("update")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequestDto dto)
    {
        var profile = await _profiles.UpdateProfileAsync(GetUserId(), dto);
        return Ok(ApiResponse<ProfileResponseDto>.Ok(profile, "Profile updated."));
    }

    /// <summary>Upload a profile photo (multipart/form-data)</summary>
    [HttpPost("photo")]
    public async Task<IActionResult> UploadPhoto(IFormFile photo)
    {
        if (photo is null || photo.Length == 0)
            return BadRequest(ApiResponse<object>.Fail("No file provided."));

        // Validate type and size
        var allowed = new[] { "image/jpeg", "image/png" };
        if (!allowed.Contains(photo.ContentType))
            return BadRequest(ApiResponse<object>.Fail("Only JPG and PNG are allowed."));
        if (photo.Length > 2 * 1024 * 1024)
            return BadRequest(ApiResponse<object>.Fail("File size must not exceed 2MB."));

        await using var stream = photo.OpenReadStream();

        // Validate file signature (magic bytes) to avoid spoofed ContentType
        if (!HasJpegSignature(stream) && !HasPngSignature(stream))
            return BadRequest(ApiResponse<object>.Fail("File content does not match JPG or PNG format."));

        var url = await _profiles.UploadPhotoAsync(
            GetUserId(), stream, photo.FileName, photo.ContentType);

        return Ok(ApiResponse<string>.Ok(url, "Photo uploaded."));
    }

    // Helper to preserve stream position and read header bytes
    private static bool HasJpegSignature(Stream s)
    {
        if (s is null) return false;

        if (!s.CanSeek)
        {
            // Fallback: copy to MemoryStream and inspect
            using var ms = new MemoryStream();
            s.CopyTo(ms);
            ms.Position = 0;
            return HasJpegSignature(ms);
        }

        var orig = s.Position;
        try
        {
            var header = new byte[3];
            var read = s.Read(header, 0, header.Length);
            return read == 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
        }
        finally
        {
            s.Position = orig;
        }
    }

    private static bool HasPngSignature(Stream s)
    {
        if (s is null) return false;

        if (!s.CanSeek)
        {
            using var ms = new MemoryStream();
            s.CopyTo(ms);
            ms.Position = 0;
            return HasPngSignature(ms);
        }

        var orig = s.Position;
        try
        {
            var header = new byte[8];
            var read = s.Read(header, 0, header.Length);
            if (read != 8) return false;
            var pngHeader = new byte[] { 0x89, (byte)'P', (byte)'N', (byte)'G', 0x0D, 0x0A, 0x1A, 0x0A };
            for (int i = 0; i < 8; i++)
            {
                if (header[i] != pngHeader[i]) return false;
            }
            return true;
        }
        finally
        {
            s.Position = orig;
        }
    }
}
