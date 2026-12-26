namespace RoomBooking.Web.Application.Time;

public static class RomeTimeConverter
{
    private static readonly TimeZoneInfo RomeTimeZone = ResolveRomeTimeZone();

    public static DateTime ToRomeTime(DateTime utcDateTime)
    {
        var normalizedUtc = utcDateTime.Kind == DateTimeKind.Utc
            ? utcDateTime
            : DateTime.SpecifyKind(utcDateTime, DateTimeKind.Utc);

        return TimeZoneInfo.ConvertTimeFromUtc(normalizedUtc, RomeTimeZone);
    }

    public static DateTime RomeToUtc(DateTime romeLocalDateTime)
    {
        var unspecified = DateTime.SpecifyKind(romeLocalDateTime, DateTimeKind.Unspecified);
        return TimeZoneInfo.ConvertTimeToUtc(unspecified, RomeTimeZone);
    }

    public static (DateTime DayStartUtc, DateTime DayEndUtc) GetRomeDayBoundsUtc(DateOnly romeDate)
    {
        var startRome = romeDate.ToDateTime(TimeOnly.MinValue);
        var endRome = romeDate.AddDays(1).ToDateTime(TimeOnly.MinValue);
        return (RomeToUtc(startRome), RomeToUtc(endRome));
    }

    private static TimeZoneInfo ResolveRomeTimeZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Europe/Rome");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("W. Europe Standard Time");
        }
    }
}

