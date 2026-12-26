using Microsoft.AspNetCore.Identity;

namespace RoomBooking.Web.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
}
