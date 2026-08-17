namespace Course1.Models;

using FluentValidation;

public record CreateUserDTO(
    string Email,
    string Password
);

public record LoginUserDTO(
    string Email,
    string Password
);


public class CreateUserValidator : AbstractValidator<CreateUserDTO>
{
    public CreateUserValidator()
    {
        RuleFor(x => x.Email)
        .EmailAddress()
        .WithMessage("Email must be a valid email");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(8).WithMessage("Password at least have 8 character")
            .Matches(@"[A-Z]").WithMessage("At least one upper letter")
            .Matches(@"[a-z]").WithMessage("At least one lower letter")
            .Matches(@"[0-9]").WithMessage("At least one number")
            .Matches(@"([^a-zA-Z0-9])").WithMessage("At least one special character");
    }
}

public class LoginUserValidator : AbstractValidator<LoginUserDTO>
{
    public LoginUserValidator()
    {
        RuleFor(x => x.Email)
        .EmailAddress()
        .WithMessage("Email must be a valid email");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required");
    }
}