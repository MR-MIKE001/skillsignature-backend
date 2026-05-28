using FluentValidation;
using skillSignature.Application.DTOs.Project;

namespace skillSignature.Application.Validators
{
    public class CreateProjectValidator : AbstractValidator<CreateProjectRequestDto>
    {
        public CreateProjectValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Project title is required.")
                .MaximumLength(80);

            RuleFor(x => x.Description)
                .NotEmpty()
                .MinimumLength(20).WithMessage("Description must be at least 20 characters.")
                .MaximumLength(500);

            RuleFor(x => x.GitHubUrl)
                .NotEmpty().WithMessage("GitHub URL is required.")
                .Must(u => Uri.TryCreate(u, UriKind.Absolute, out _))
                .WithMessage("GitHub URL must be a valid URL.");

            RuleFor(x => x.LiveDemoUrl)
                .Must(u => u == null || Uri.TryCreate(u, UriKind.Absolute, out _))
                .WithMessage("Live demo URL must be a valid URL if provided.");

            RuleFor(x => x.TechStack)
                .NotEmpty().WithMessage("At least one tech stack item is required.");
        }
    }

}
