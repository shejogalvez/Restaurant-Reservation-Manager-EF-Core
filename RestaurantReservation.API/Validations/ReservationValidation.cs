using FluentValidation;
using RestaurantReservation.API.dto;

namespace RestaurantReservation.API.Validations
{
    internal class ReservationValidation : AbstractValidator<ReservationDto>
    {
        public ReservationValidation()
        {
            RuleFor(x => x.CustomerId)
                .NotEmpty().WithMessage("CustomerId is required");
            RuleFor(x => x.TableId)
                .NotEmpty().WithMessage("TableId is required");
            RuleFor(x => x.ReservationDate)
                .NotEmpty().WithMessage("ReservationDate is required")
                .GreaterThan(DateTime.Now).WithMessage("Cannot make a reservation in the past");
            RuleFor(x => x.PartySize)
                .NotEmpty().WithMessage("PartySize is required")
                .GreaterThan((short) 0).WithMessage("PartySize must be greater than 0");
        }
    }
}