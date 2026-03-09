using HMS.Application.DTOs.Manager;
using HMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HMS.API.Controllers;

[Route("api/hotels/{hotelId}/managers")] 
[ApiController]
[Authorize(Roles = "Admin")] 
public class ManagersController : ControllerBase
{
    private readonly IIManagerService _managerService;

    public ManagersController(IIManagerService managerService)
    {
        _managerService = managerService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(int hotelId)
    {
        var response = await _managerService.GetManagersByHotelAsync(hotelId);
        return Ok(response);
    }

    [HttpGet("{managerId}")]
    public async Task<IActionResult> GetById(int hotelId, int managerId)
    {
        var response = await _managerService.GetManagerByIdAsync(hotelId, managerId);
        if (!response.Success) return NotFound(response);

        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> Create(int hotelId, [FromBody] CreateManagerDto dto)
    {
        var response = await _managerService.CreateManagerAsync(hotelId, dto);
        if (!response.Success) return BadRequest(response);

        return CreatedAtAction(nameof(GetById), new { hotelId = hotelId, managerId = response.Data?.Id }, response);
    }

    [HttpPut("{managerId}")]
    public async Task<IActionResult> Update(int hotelId, int managerId, [FromBody] CreateManagerDto dto)
    {
        var response = await _managerService.UpdateManagerAsync(hotelId, managerId, dto);
        if (!response.Success) return BadRequest(response);

        return Ok(response);
    }

    [HttpDelete("{managerId}")]
    public async Task<IActionResult> Delete(int hotelId, int managerId)
    {
        var response = await _managerService.DeleteManagerAsync(hotelId, managerId);
        if (!response.Success) return BadRequest(response);

        return Ok(response);
    }
}