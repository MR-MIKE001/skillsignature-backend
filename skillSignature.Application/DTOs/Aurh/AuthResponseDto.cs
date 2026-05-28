namespace skillSignature.Application.DTOs.Auth
{
    public record AuthResponseDto(
     string Token,
     int UserId,
     string FullName,
     string Email,
     string Role
 );

}
