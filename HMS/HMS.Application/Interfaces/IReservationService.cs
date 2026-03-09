using HMS.Application.DTOs.Reservation;
using HMS.Application.Models;

namespace HMS.Application.Interfaces;

public interface IReservationService
{
    Task<BaseResponse<IEnumerable<ReservationDto>>> GetReservationsAsync(int hotelId, int? guestId, int? roomId, DateTime? date, bool? isActive);
    Task<BaseResponse<ReservationDto>> CreateReservationAsync(int hotelId, CreateReservationDto dto);
    Task<BaseResponse<bool>> UpdateReservationAsync(int hotelId, int reservationId, UpdateReservationDto dto);
    Task<BaseResponse<bool>> DeleteReservationAsync(int hotelId, int reservationId);
}