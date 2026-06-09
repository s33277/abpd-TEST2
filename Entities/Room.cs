using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APBD_Test2.Entities;

[Table("Rooms")]
public class Room
{
    [Key]
    public int RoomId { get; set; }

    [Column(TypeName = "varchar(10)")] public string RoomNumber { get; set; } = null!;

    [Column(TypeName = "varchar(50)")] public string Type { get; set; } = null!;
    
    [Column(TypeName = "decimal(10,2)")]
    public decimal PricePerNight { get; set; }
    
    public int Floor { get; set; }
    
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}