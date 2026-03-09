using HMS.Application.DTOs.Hotel;
using HMS.Application.Models;

namespace HMS.Application.Interfaces;

public interface IHotelService
{
    Task<BaseResponse<IEnumerable<HotelDto>>> GetAllHotelsAsync(string? country, string? city, int? rating);
    Task<BaseResponse<HotelDto>> GetHotelByIdAsync(int id);
    Task<BaseResponse<HotelDto>> CreateHotelAsync(CreateHotelDto dto);
    Task<BaseResponse<bool>> UpdateHotelAsync(int id, CreateHotelDto dto);
    Task<BaseResponse<bool>> DeleteHotelAsync(int id);
}