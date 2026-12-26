using FluentValidation;
using RoomBooking.Web.Application.DTOs;

namespace RoomBooking.Web.Application.Validation;

public class CreateRoomDtoValidator : AbstractValidator<CreateRoomDto>
{
    public CreateRoomDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Floor).InclusiveBetween(0, 20);
        RuleFor(x => x.Capacity).InclusiveBetween(1, 50);
    }
}

public class UpdateRoomDtoValidator : AbstractValidator<UpdateRoomDto>
{
    public UpdateRoomDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Floor).InclusiveBetween(0, 20);
        RuleFor(x => x.Capacity).InclusiveBetween(1, 50);
    }
}
