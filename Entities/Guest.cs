using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APBD_Test2.Entities;

[Table("Guests")]
public class Guest
{
    [Key]
    public int Id { get; set; }

    [Column(TypeName = "varchar(50)")]
    public string FirstName { get; set; } = null!;
    
    [Column(TypeName = "varchar(100)")]
    public string LastName { get; set; } = null!;
    
    [Column(TypeName = "varchar(100)")]
    public string Email { get; set; } = null!;
    
    [Column(TypeName = "varchar(9)")]
    public string Phone { get; set; } = null!;
    
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}