using HMS.Application.DTOs.Guest;
using HMS.Application.Models;

namespace HMS.Application.Interfaces;

public interface IGuestService
{
    Task<BaseResponse<IEnumerable<GuestDto>>> GetAllGuestsAsync();
    Task<BaseResponse<GuestDto>> GetGuestByIdAsync(int id);
    Task<BaseResponse<bool>> UpdateGuestAsync(int id, UpdateGuestDto dto);
    Task<BaseResponse<bool>> DeleteGuestAsync(int id);
}