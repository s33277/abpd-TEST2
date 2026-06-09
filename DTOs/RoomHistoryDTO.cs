namespace APBD_Test2.DTOs;

public class RoomHistoryDTO
{
    public int RoomId { get; set; }
    public string RoomNumber { get; set; } = null!;
    public string Type { get; set; } = null!;
    public decimal PricePerNight { get; set; }
    public int Floor { get; set; }
    public ICollection<RoomReservationDTO> Reservations = new List<RoomReservationDTO>();
}

public class RoomReservationDTO
{
    public int ReservationId { get; set; }
    public RoomGuestDTO Guest { get; set; } = null!;
    public DateTime CheckInDate { get; set; }
    public DateTime? CheckOutDate { get; set; }
    public string Status { get; set; } = null!;
    public ICollection<RoomReservationServiceDTO> ReservationServices = new List<RoomReservationServiceDTO>();
}

public class RoomGuestDTO
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
}

public class RoomReservationServiceDTO
{
    public int Quantity { get; set; }
    public DateTime ServiceDate { get; set; }
    public RoomServiceDTO Service { get; set; } = null!;
}

public class RoomServiceDTO
{
    public int ServiceId { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }
    public int DurationMinutes { get; set; }
}