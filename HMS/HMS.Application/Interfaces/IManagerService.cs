using HMS.Application.DTOs.Manager;
using HMS.Application.Models;

namespace HMS.Application.Interfaces;

public interface IIManagerService
{
    Task<BaseResponse<IEnumerable<ManagerDto>>> GetManagersByHotelAsync(int hotelId);
    Task<BaseResponse<ManagerDto>> GetManagerByIdAsync(int hotelId, int managerId);
    Task<BaseResponse<ManagerDto>> CreateManagerAsync(int hotelId, CreateManagerDto dto);
    Task<BaseResponse<bool>> UpdateManagerAsync(int hotelId, int managerId, CreateManagerDto dto);
    Task<BaseResponse<bool>> DeleteManagerAsync(int hotelId, int managerId);
    Task<bool> IsManagerOfHotelAsync(string email, int hotelId);
}