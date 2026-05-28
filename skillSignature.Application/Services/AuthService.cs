using BCrypt.Net;
using skillSignature.Application.DTOs.Auth;
using skillSignature.Domain.Interfaces.Repositories;
using skillSignature.Domain.Interfaces.Services;
using skillSignature.Domain.Entities;
using skillSignature.Domain.Exceptions;

public interface IAuthService
{
    Task<AuthResponseDto> SignUpAsync(SignUpRequestDto dto);
    Task<AuthResponseDto> LoginAsync(LoginRequestDto dto);
}

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IProfileRepository _profiles;
    private readonly IJwtService _jwt;

    public AuthService(
        IUserRepository users,
        IProfileRepository profiles,
        IJwtService jwt)
    {
        _users = users ?? throw new ArgumentNullException(nameof(users));
        _profiles = profiles ?? throw new ArgumentNullException(nameof(profiles));
        _jwt = jwt ?? throw new ArgumentNullException(nameof(jwt));
    }

    public async Task<AuthResponseDto> SignUpAsync(SignUpRequestDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        // 1. Normalize inputs up front
        var email = dto.Email.ToLowerInvariant().Trim();
        var fullName = dto.FullName.Trim();

        // 2. Check for duplicate email
        if (await _users.EmailExistsAsync(email))
            throw new ConflictException("An account with this email already exists.");

        // 3. Hash the password — NEVER store plain text
        var hash = BCrypt.Net.BCrypt.HashPassword(dto.Password, workFactor: 12);

        // 4. Create the user
        var user = new User
        {
            FullName = fullName,
            Email = email,
            PasswordHash = hash,
        };
        await _users.CreateAsync(user);

        // 5. Auto-create a blank developer profile
        var profile = new skillSignature.Domain.Entities.DeveloperProfile
        {
            UserId = user.Id,
            PrimarySkill = dto.PrimarySkill,
            Country = dto.Country,
        };
        await _profiles.CreateAsync(profile);

        // 6. Generate JWT and return
        return BuildResponse(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var email = dto.Email.ToLowerInvariant().Trim();

        // 1. Look up user — return generic message to prevent email enumeration
        var user = await _users.GetByEmailAsync(email)
                   ?? throw new UnauthorizedException("Invalid email or password.");

        // 2. Check account is active before verifying password (fail fast)
        if (!user.IsActive)
            throw new UnauthorizedException("Your account has been suspended.");

        // 3. Verify password
        if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            throw new UnauthorizedException("Invalid email or password.");

        // 4. Update last login timestamp
        user.LastLoginAt = DateTime.UtcNow;
        await _users.UpdateAsync(user);

        return BuildResponse(user);
    }

    // ── Helpers ────────────────────────────────────────────────────────────────

    private AuthResponseDto BuildResponse(User user)
    {
        var token = _jwt.GenerateToken(user);
        return new AuthResponseDto(token, user.Id, user.FullName, user.Email, user.Role.ToString());
    }
}