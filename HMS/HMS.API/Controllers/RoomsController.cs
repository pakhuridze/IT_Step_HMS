using HMS.Application.DTOs.Room;
using HMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HMS.API.Controllers;

[Route("api/hotels/{hotelId}/rooms")]
[ApiController]
public class RoomsController : ControllerBase
{
    private readonly IRoomService _roomService;
    private readonly IIManagerService _managerService; 

    public RoomsController(IRoomService roomService, IIManagerService managerService)
    {
        _roomService = roomService;
        _managerService = managerService;
    }

    private async Task<bool> HasAccessToManageHotel(int hotelId)
    {
        if (User.IsInRole("Admin")) return true;

        if (User.IsInRole("Manager"))
        {
            var email = User.Identity?.Name;
            if (string.IsNullOrEmpty(email)) return false;

            return await _managerService.IsManagerOfHotelAsync(email, hotelId);
        }

        return false;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetAllRooms(int hotelId, [FromQuery] decimal? minPrice, [FromQuery] decimal? maxPrice, [FromQuery] DateTime? availableDate)
    {
        var response = await _roomService.GetRoomsAsync(hotelId, minPrice, maxPrice, availableDate);
        return Ok(response);
    }

    [AllowAnonymous]
    [HttpGet("{roomId}")]
    public async Task<IActionResult> GetRoomById(int hotelId, int roomId)
    {
        var response = await _roomService.GetRoomByIdAsync(hotelId, roomId);
        if (!response.Success) return NotFound(response);

        return Ok(response);
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPost]
    public async Task<IActionResult> CreateRoom(int hotelId, [FromBody] CreateRoomDto dto)
    {
        if (!await HasAccessToManageHotel(hotelId))
            return Forbid("თქვენ არ გაქვთ ამ სასტუმროს მართვის უფლება."); // 403 Forbidden

        var response = await _roomService.CreateRoomAsync(hotelId, dto);
        if (!response.Success) return BadRequest(response);

        return CreatedAtAction(nameof(GetRoomById), new { hotelId = hotelId, roomId = response.Data?.Id }, response);
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPut("{roomId}")]
    public async Task<IActionResult> UpdateRoom(int hotelId, int roomId, [FromBody] CreateRoomDto dto)
    {
        if (!await HasAccessToManageHotel(hotelId))
            return Forbid();

        var response = await _roomService.UpdateRoomAsync(hotelId, roomId, dto);
        if (!response.Success) return BadRequest(response);

        return Ok(response);
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpDelete("{roomId}")]
    public async Task<IActionResult> DeleteRoom(int hotelId, int roomId)
    {
        if (!await HasAccessToManageHotel(hotelId))
            return Forbid();

        var response = await _roomService.DeleteRoomAsync(hotelId, roomId);
        if (!response.Success) return BadRequest(response);

        return Ok(response);
    }
}