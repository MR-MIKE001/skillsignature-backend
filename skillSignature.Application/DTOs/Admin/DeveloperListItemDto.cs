namespace skillSignature.Application.DTOs.Admin
{
    public record DeveloperListItemDto(
    int UserId,
    string FullName,
    string Email,
    string PrimarySkill,
    string VerificationStatus,
    bool IsActive,
    DateTime CreatedAt,
    string? ProfilePhotoUrl
);

}
