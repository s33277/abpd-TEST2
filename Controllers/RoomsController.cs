using APBD_Test2.Data;
using APBD_Test2.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APBD_Test2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    private readonly AppDbContext _context;
    public RoomsController(AppDbContext context)
    {
        _context = context;
    }
    

    [HttpGet("{id:int}/guests")]
    public async Task<IActionResult> GetRoomHistory(int id)
    {
        var roomDTO = await _context.Rooms
            .Where(r => r.RoomId == id)
            .Select(r => new RoomHistoryDTO
            {
                RoomId = r.RoomId,
                RoomNumber = r.RoomNumber,
                Type = r.Type,
                PricePerNight = r.PricePerNight,
                Floor = r.Floor,
                Reservations = _context.Reservations
                    .Where(res => res.RoomId == id) 
                    .Select(res => new RoomReservationDTO
                    {
                        ReservationId = res.ReservationId,
                        CheckInDate = res.CheckInDate,
                        CheckOutDate = res.CheckOutDate,
                        Status = res.Status,
                        Guest = _context.Guests
                            .Where(g => g.Id == res.GuestsId)
                            .Select(g => new RoomGuestDTO
                            {
                                FirstName = g.FirstName,
                                LastName = g.LastName,
                                Email = g.Email,
                                Phone = g.Phone
                            }).FirstOrDefault()!,
                        ReservationServices = _context.ReservationServices
                            .Where(rs => rs.ReservationId == res.ReservationId)
                            .Select(rs => new RoomReservationServiceDTO
                            {
                                Quantity = rs.Quantity,
                                ServiceDate = rs.ServiceDate,
                                Service = _context.Services
                                    .Where(s => s.ServiceId == rs.ServiceId)
                                    .Select(s => new RoomServiceDTO
                                    {
                                        ServiceId = s.ServiceId,
                                        Name = s.Name,
                                        Description = s.Description,
                                        Price = s.Price,
                                        DurationMinutes = s.DurationMinutes
                                    }).FirstOrDefault()!
                            }).ToList()
                    }).ToList()
            })
            .FirstOrDefaultAsync();

        if (roomDTO is null)
        {
            return NotFound($"Room with ID {id} not found");
        }

        return Ok(roomDTO);
    }
    
}