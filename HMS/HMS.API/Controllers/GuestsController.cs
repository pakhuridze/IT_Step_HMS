using HMS.Application.DTOs.Guest;
using HMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HMS.API.Controllers;

[Route("api/guests")]
[ApiController]
[Authorize] // ნებისმიერ ავტორიზებულ პირს (Admin, Manager, Guest) შეუძლია წვდომა, მაგრამ ქვემოთ შევზღუდავთ
public class GuestsController : ControllerBase
{
    private readonly IGuestService _guestService;

    public GuestsController(IGuestService guestService)
    {
        _guestService = guestService;
    }

    [Authorize(Roles = "Admin,Manager")] // ყველა სტუმრის ნახვა მხოლოდ ადმინს/მენეჯერს შეუძლია
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var response = await _guestService.GetAllGuestsAsync();
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var response = await _guestService.GetGuestByIdAsync(id);
        if (!response.Success) return NotFound(response);

        return Ok(response);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateGuestDto dto)
    {
        var response = await _guestService.UpdateGuestAsync(id, dto);
        if (!response.Success) return BadRequest(response);

        return Ok(response);
    }

    [Authorize(Roles = "Admin")] // სტუმრის წაშლა მარტო ადმინს მივცეთ
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _guestService.DeleteGuestAsync(id);
        if (!response.Success) return BadRequest(response);

        return Ok(response);
    }
}