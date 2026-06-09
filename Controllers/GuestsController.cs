using APBD_Test2.Data;
using APBD_Test2.DTOs;
using APBD_Test2.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APBD_Test2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GuestsController : ControllerBase
{
    private readonly AppDbContext _context; 
    public GuestsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> CreateGuestWithReservation([FromBody] NewGuestWithReservationRequest request)
    { if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (request.Reservation.CheckInDate.Date < DateTime.UtcNow.Date)
        {
            return BadRequest("The check-in date cannot be earlier than the current date.");
        }

        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var roomExists = await _context.Rooms
                .AnyAsync(r => r.RoomId == request.Reservation.RoomId);

            if (!roomExists)
            {
                return NotFound($"Room with ID {request.Reservation.RoomId} does not exist.");
            }

            var newGuest = new Guest
            {
                FirstName = request.Guest.FirstName,
                LastName = request.Guest.LastName,
                Email = request.Guest.Email,
                Phone = request.Guest.Phone
            };

            _context.Guests.Add(newGuest);
            await _context.SaveChangesAsync();

            var newReservation = new Reservation
            {
                GuestsId = newGuest.Id,
                RoomId = request.Reservation.RoomId,
                CheckInDate = request.Reservation.CheckInDate,
                CheckOutDate = null,
                Status = "Booked"    
            };

            _context.Reservations.Add(newReservation);
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return Created($"/api/guests/{newGuest.Id}", new
            {
                GuestId = newGuest.Id,
                newGuest.FirstName,
                newGuest.LastName,
                ReservationId = newReservation.ReservationId,
                newReservation.RoomId,
                newReservation.CheckInDate,
                newReservation.Status
            });
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            return StatusCode(500, "An error occurred while processing your request. Transaction rolled back.");
        }
    }
}