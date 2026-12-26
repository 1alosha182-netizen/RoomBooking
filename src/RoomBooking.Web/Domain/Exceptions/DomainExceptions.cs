namespace RoomBooking.Web.Domain.Exceptions;

public class BadRequestException : Exception
{
    public BadRequestException(string message) : base(message) { }
}

public class ForbiddenException : Exception
{
    public ForbiddenException(string message) : base(message) { }
}

public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}

public class ConflictException : Exception
{
    public ConflictException(string message) : base(message) { }
}

public class RoomDeactivationConflictException : ConflictException
{
    public int FutureActiveBookingsCount { get; }

    public RoomDeactivationConflictException(int futureActiveBookingsCount)
        : base($"Cannot deactivate room while it has {futureActiveBookingsCount} future active bookings.")
    {
        FutureActiveBookingsCount = futureActiveBookingsCount;
    }
}
