
using FluentValidation;

namespace Uni.Contracts.DTOs.Requests.AccountRequests;
public class CreateRegisterReqValidation : AbstractValidator<RegisterRequest>
    {
    public CreateRegisterReqValidation()
        {
        RuleFor(x => x.UserName).
            NotEmpty()
            .WithMessage("Username is required");

        RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email");

        RuleFor(x => x.Password)
         .NotEmpty().WithMessage("Password is required")
         .MinimumLength(8).WithMessage("Password must be at least 8 characters")
         .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter")
         .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter")
         .Matches("[0-9]").WithMessage("Password must contain at least one digit")
         .Matches("[^a-zA-Z0-9]").WithMessage("Password must contain at least one special character");


        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.Password)
            .WithMessage("Passwords do not match");

        RuleFor(x => x.UniversityMajor)
            .NotEmpty()
            .WithMessage("University major is required");

        RuleForEach(x => x.Skills)
            .NotEmpty()
            .WithMessage("Skill cannot be empty");

        }
    }

