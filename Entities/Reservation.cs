using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APBD_Test2.Entities;

[Table("Reservations")]
public class Reservation
{
    [Key]
    public int ReservationId { get; set; }
    
    public int GuestsId { get; set; }
    [ForeignKey("GuestsId")]
    public Guest Guest { get; set; } = null!;
    
    public int RoomId { get; set; }
    [ForeignKey("RoomId")]
    public Room Room { get; set; } = null!;
    
    public DateTime CheckInDate  { get; set; }
    public DateTime? CheckOutDate { get; set; }

    [Column(TypeName = "varchar(50)")]
    public string Status { get; set; } = null!;

    public ICollection<ReservationService> ReservationServices { get; set; } = new List<ReservationService>();
}