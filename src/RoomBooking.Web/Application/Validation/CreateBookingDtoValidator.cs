using FluentValidation;
using RoomBooking.Web.Application.DTOs;

namespace RoomBooking.Web.Application.Validation;

public class CreateBookingDtoValidator : AbstractValidator<CreateBookingDto>
{
    public CreateBookingDtoValidator()
    {
        RuleFor(x => x.RoomId).GreaterThan(0);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Description).MaximumLength(500).When(x => x.Description is not null);
        RuleFor(x => x.EndTimeUtc).GreaterThan(x => x.StartTimeUtc);
    }
}
