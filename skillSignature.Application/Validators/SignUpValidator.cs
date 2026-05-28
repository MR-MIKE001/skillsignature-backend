using FluentValidation;
using skillSignature.Application.DTOs.Auth;

namespace skillSignature.Application.Validators
{
    public class SignUpValidator : AbstractValidator<SignUpRequestDto>
    {
        public SignUpValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full name is required.")
                .MinimumLength(2).WithMessage("Name must be at least 2 characters.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("A valid email address is required.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MinimumLength(8).WithMessage("Password must be at least 8 characters.")
                .Matches(@"[0-9]").WithMessage("Password must contain at least one number.");

            RuleFor(x => x.Country)
                .NotEmpty().WithMessage("Country is required.");

            RuleFor(x => x.PrimarySkill)
                .NotEmpty().WithMessage("Primary skill is required.");
        }
    }

}
