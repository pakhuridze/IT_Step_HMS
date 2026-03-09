using AutoMapper;
using HMS.Application.DTOs.Room;
using HMS.Application.Interfaces;
using HMS.Application.Models;
using HMS.Domain.Entities;

namespace HMS.Application.Services;

public class RoomService : IRoomService
{
    private readonly IGenericRepository<Room> _roomRepository;
    private readonly IGenericRepository<Hotel> _hotelRepository;
    private readonly IGenericRepository<ReservationRoom> _reservationRoomRepo;
    private readonly IGenericRepository<Reservation> _reservationRepo;
    private readonly IMapper _mapper;

    public RoomService(
        IGenericRepository<Room> roomRepository,
        IGenericRepository<Hotel> hotelRepository,
        IGenericRepository<ReservationRoom> reservationRoomRepo,
        IGenericRepository<Reservation> reservationRepo,
        IMapper mapper)
    {
        _roomRepository = roomRepository;
        _hotelRepository = hotelRepository;
        _reservationRoomRepo = reservationRoomRepo;
        _reservationRepo = reservationRepo;
        _mapper = mapper;
    }

    // 1. ოთახების ძებნა ფილტრაციით
    public async Task<BaseResponse<IEnumerable<RoomDto>>> GetRoomsAsync(int hotelId, decimal? minPrice, decimal? maxPrice, DateTime? availableDate)
    {
        var rooms = await _roomRepository.FindAsync(r =>
            r.HotelId == hotelId &&
            (!minPrice.HasValue || r.Price >= minPrice.Value) &&
            (!maxPrice.HasValue || r.Price <= maxPrice.Value));

        // ლოგიკა: ამოვიღოთ ის ოთახები, რომლებიც არჩეულ თარიღზე ჯავშანში არ ფიქსირდება
        if (availableDate.HasValue)
        {
            var activeReservations = await _reservationRepo.FindAsync(r =>
                r.CheckInDate <= availableDate.Value && r.CheckOutDate > availableDate.Value);

            var activeResIds = activeReservations.Select(r => r.Id).ToList();

            var occupiedLinks = await _reservationRoomRepo.FindAsync(rr => activeResIds.Contains(rr.ReservationId));
            var occupiedRoomIds = occupiedLinks.Select(rr => rr.RoomId).ToList();

            // ვტოვებთ მხოლოდ თავისუფალ ოთახებს
            rooms = rooms.Where(r => !occupiedRoomIds.Contains(r.Id));
        }

        var dtos = _mapper.Map<IEnumerable<RoomDto>>(rooms);
        return BaseResponse<IEnumerable<RoomDto>>.SuccessResponse(dtos);
    }

    // 2. ოთახის წამოღება ID-ით
    public async Task<BaseResponse<RoomDto>> GetRoomByIdAsync(int hotelId, int roomId)
    {
        var room = await _roomRepository.GetByIdAsync(roomId);
        if (room == null || room.HotelId != hotelId)
            return BaseResponse<RoomDto>.FailureResponse("ოთახი ვერ მოიძებნა ამ სასტუმროში");

        return BaseResponse<RoomDto>.SuccessResponse(_mapper.Map<RoomDto>(room));
    }

    // 3. ოთახის დამატება
    public async Task<BaseResponse<RoomDto>> CreateRoomAsync(int hotelId, CreateRoomDto dto)
    {
        if (dto.Price <= 0)
            return BaseResponse<RoomDto>.FailureResponse("ფასი უნდა იყოს 0-ზე მეტი");

        var hotel = await _hotelRepository.GetByIdAsync(hotelId);
        if (hotel == null)
            return BaseResponse<RoomDto>.FailureResponse("მითითებული სასტუმრო არ არსებობს");

        var room = _mapper.Map<Room>(dto);
        room.HotelId = hotelId;

        await _roomRepository.AddAsync(room);
        await _roomRepository.SaveChangesAsync();

        return BaseResponse<RoomDto>.SuccessResponse(_mapper.Map<RoomDto>(room), "ოთახი წარმატებით დაემატა");
    }

    // 4. ოთახის განახლება
    public async Task<BaseResponse<bool>> UpdateRoomAsync(int hotelId, int roomId, CreateRoomDto dto)
    {
        if (dto.Price <= 0)
            return BaseResponse<bool>.FailureResponse("ფასი უნდა იყოს 0-ზე მეტი");

        var room = await _roomRepository.GetByIdAsync(roomId);
        if (room == null || room.HotelId != hotelId)
            return BaseResponse<bool>.FailureResponse("ოთახი ვერ მოიძებნა");

        room.Name = dto.Name;
        room.Price = dto.Price;

        _roomRepository.Update(room);
        await _roomRepository.SaveChangesAsync();

        return BaseResponse<bool>.SuccessResponse(true, "ოთახი განახლდა");
    }

    // 5. ოთახის წაშლა

    public async Task<BaseResponse<bool>> DeleteRoomAsync(int hotelId, int roomId)
    {
        var room = await _roomRepository.GetByIdAsync(roomId);
        if (room == null || room.HotelId != hotelId)
            return BaseResponse<bool>.FailureResponse("ოთახი ვერ მოიძებნა");

        // ვიღებთ ოთახის ყველა ჯავშნის კავშირს
        var existingLinks = await _reservationRoomRepo.FindAsync(rr => rr.RoomId == roomId);

        // ვამოწმებთ, რომელიმე მათგანი ხომ არ არის აქტიური ან მომავალი
        foreach (var link in existingLinks)
        {
            var reservation = await _reservationRepo.GetByIdAsync(link.ReservationId);
            if (reservation != null && reservation.CheckOutDate >= DateTime.Today)
            {
                return BaseResponse<bool>.FailureResponse("ოთახის წაშლა შეუძლებელია, რადგან მასზე ფიქსირდება აქტიური ან მომავალი ჯავშანი");
            }
        }

        _roomRepository.Delete(room);
        await _roomRepository.SaveChangesAsync();

        return BaseResponse<bool>.SuccessResponse(true, "ოთახი წაიშალა");
    }
}