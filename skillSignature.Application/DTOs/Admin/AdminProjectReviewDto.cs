namespace skillSignature.Application.DTOs.Admin
{
    public record AdminProjectReviewDto(
     string Status,          // "approved" or "rejected"
     string? RejectionReason // Required when Status = "rejected"
 );

    /// Request DTO for changing a developer's verification badge
    public record AdminVerifyDeveloperDto(string VerificationStatus);

    /// Request DTO for suspending or reactivating an account
    public record AdminUpdateStatusDto(bool IsActive);

}
