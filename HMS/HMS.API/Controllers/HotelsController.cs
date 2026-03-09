using HMS.Application.DTOs.Hotel;
using HMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HMS.API.Controllers;

[Authorize(Roles = "Admin")] 
[ApiController]
[Route("api/hotels")] 
public class HotelsController : ControllerBase
{
    private readonly IHotelService _hotelService;

    public HotelsController(IHotelService hotelService)
    {
        _hotelService = hotelService;
    }

    // GET: /api/hotels (ნახვა შეუძლია ყველას, ამიტომ ვადებთ AllowAnonymous)
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? country, [FromQuery] string? city, [FromQuery] int? rating)
    {
        var response = await _hotelService.GetAllHotelsAsync(country, city, rating);
        return Ok(response);
    }

    // GET: /api/hotels/{id}
    [AllowAnonymous]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var response = await _hotelService.GetHotelByIdAsync(id);
        if (!response.Success) return NotFound(response);

        return Ok(response);
    }

    // POST: /api/hotels (მხოლოდ ადმინისთვის)
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateHotelDto dto)
    {
        var response = await _hotelService.CreateHotelAsync(dto);
        if (!response.Success) return BadRequest(response);

        return CreatedAtAction(nameof(GetById), new { id = response.Data?.Id }, response);
    }

    // PUT: /api/hotels/{id} (მხოლოდ ადმინისთვის)
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateHotelDto dto)
    {
        var response = await _hotelService.UpdateHotelAsync(id, dto);
        if (!response.Success) return BadRequest(response);

        return Ok(response);
    }

    // DELETE: /api/hotels/{id} (მხოლოდ ადმინისთვის)
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _hotelService.DeleteHotelAsync(id);
        if (!response.Success) return BadRequest(response);

        return Ok(response);
    }
}