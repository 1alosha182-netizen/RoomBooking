using System.ComponentModel.DataAnnotations;
using RoomBooking.Web.Application.DTOs;

namespace RoomBooking.Web.Models.ViewModels;

public class AdminRoomListViewModel
{
    public IReadOnlyList<RoomDto> Rooms { get; init; } = Array.Empty<RoomDto>();
}

public class AdminRoomFormViewModel
{
    public int? Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(0, 20)]
    public int Floor { get; set; }

    [Range(1, 50)]
    public int Capacity { get; set; }

    public bool HasProjector { get; set; }
    public bool HasTv { get; set; }
    public bool IsActive { get; set; } = true;
}
