using FluentValidation;
using RestaurantReservation.API.dto;

namespace RestaurantReservation.API.Validations
{
    internal class UserValidation : AbstractValidator<UserDto>
    {
        public UserValidation()
        {
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Username is required");
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required")
                .MinimumLength(8).WithMessage("Your password length must be at least 8")
                .Matches(@"[A-Z]+").WithMessage("Your password must contain at least one uppercase letter")
                .Matches(@"[a-z]+").WithMessage("Your password must contain at least one lowercase letter")
                .Matches(@"[0-9]+").WithMessage("Your password must contain at least one number")
                .Matches(@"[-+_!@#$%^&*.,?]+").WithMessage("Your password must contain at least one symbol");
        }
    }
}