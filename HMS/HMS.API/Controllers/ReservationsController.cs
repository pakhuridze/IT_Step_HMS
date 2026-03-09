using HMS.Application.DTOs.Reservation;
using HMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HMS.API.Controllers;

[Route("api/hotels/{hotelId}/reservations")] // Hotel-centric endpoint
[ApiController]
[Authorize] // ავტორიზაცია აუცილებელია
public class ReservationsController : ControllerBase
{
    private readonly IReservationService _reservationService;

    public ReservationsController(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    // --- ახალი მეთოდი: ჯავშნების ძიება და ფილტრაცია ---
    [HttpGet]
    [Authorize(Roles = "Admin,Manager")] // ჯავშნების სიის ნახვა მხოლოდ ადმინისტრაციას შეუძლია
    public async Task<IActionResult> GetAll(
        int hotelId,
        [FromQuery] int? guestId,
        [FromQuery] int? roomId,
        [FromQuery] DateTime? date,
        [FromQuery] bool? isActive)
    {
        var response = await _reservationService.GetReservationsAsync(hotelId, guestId, roomId, date, isActive);
        return Ok(response);
    }


    [HttpGet("my")]
    [Authorize(Roles = "Guest")]  
    public async Task<IActionResult> GetMyReservations(int hotelId)
    {
        
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userIdClaim))
        {
            return Unauthorized("მომხმარებელი ვერ იდენტიფიცირდა.");
        }

        int guestId = int.Parse(userIdClaim);
          
        var response = await _reservationService.GetReservationsAsync(
            hotelId,
            guestId,
            null,
            null,
            null
        );

        return Ok(response);
    }


    [HttpPost]
    [Authorize(Roles = "Guest,Admin")] // სტუმარი აკეთებს ჯავშანს
    public async Task<IActionResult> Create(int hotelId, [FromBody] CreateReservationDto dto)
    {
        var response = await _reservationService.CreateReservationAsync(hotelId, dto);
        if (!response.Success) return BadRequest(response);

        return Ok(response);
    }

    [HttpPut("{reservationId}")]
    [Authorize(Roles = "Guest,Admin,Manager")]
    public async Task<IActionResult> Update(int hotelId, int reservationId, [FromBody] UpdateReservationDto dto)
    {
        var response = await _reservationService.UpdateReservationAsync(hotelId, reservationId, dto);
        if (!response.Success) return BadRequest(response);

        return Ok(response);
    }

    [HttpDelete("{reservationId}")]
    [Authorize(Roles = "Guest,Admin,Manager")]
    public async Task<IActionResult> Delete(int hotelId, int reservationId)
    {
        var response = await _reservationService.DeleteReservationAsync(hotelId, reservationId);
        if (!response.Success) return BadRequest(response);

        return Ok(response);
    }
}