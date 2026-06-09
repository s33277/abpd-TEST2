using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APBD_Test2.Entities;

[Table("Services")]
public class Service
{
    [Key]
    public int ServiceId { get; set; }
    
    [Column(TypeName = "varchar(100)")]
    public string Name { get; set; } = null!;
    
    [Column(TypeName = "varchar(200)")]
    public string Description { get; set; } = null!;
    
    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }
    
    public int DurationMinutes { get; set; }
    
    public ICollection<ReservationService> ReservationServices { get; set; } = new List<ReservationService>();
}