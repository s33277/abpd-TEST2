using System.ComponentModel.DataAnnotations;

namespace APBD_Test2.DTOs;

public class GuestCreateDTO
{
    [Required]
    [MaxLength(50)]
    public string FirstName { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = null!;

    [Required]
    [EmailAddress]
    [MaxLength(100)]
    public string Email { get; set; } = null!;

    [Required]
    [MaxLength(9)]
    public string Phone { get; set; } = null!;
}

public class GuestReservationDTO
{
    [Required]
    public int RoomId { get; set; }

    [Required]
    public DateTime CheckInDate { get; set; }
}

public class NewGuestWithReservationRequest
{
    [Required]
    public GuestCreateDTO Guest { get; set; } = null!;

    [Required]
    public GuestReservationDTO Reservation { get; set; } = null!;
}