using HMS.Application.DTOs.Room;
using HMS.Application.Models;

namespace HMS.Application.Interfaces;

public interface IRoomService
{
    // ოთახების წამოღება (სურვილისამებრ ფასის ფილტრით)
    Task<BaseResponse<IEnumerable<RoomDto>>> GetRoomsAsync(int hotelId, decimal? minPrice, decimal? maxPrice, DateTime? availableDate);
    Task<BaseResponse<RoomDto>> GetRoomByIdAsync(int hotelId, int roomId);
    Task<BaseResponse<RoomDto>> CreateRoomAsync(int hotelId, CreateRoomDto dto);
    Task<BaseResponse<bool>> UpdateRoomAsync(int hotelId, int roomId, CreateRoomDto dto);
    Task<BaseResponse<bool>> DeleteRoomAsync(int hotelId, int roomId);
}