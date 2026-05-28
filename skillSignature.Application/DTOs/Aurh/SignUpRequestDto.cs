namespace skillSignature.Application.DTOs.Auth
{
    public record SignUpRequestDto(
    string FullName,
    string Email,
    string Password,
    string Country,
    string PrimarySkill
);

}
