using AutoMapper;
using HMS.Application.DTOs.Reservation;
using HMS.Application.Interfaces;
using HMS.Application.Models;
using HMS.Domain.Entities;

namespace HMS.Application.Services;

public class ReservationService : IReservationService
{
    private readonly IGenericRepository<Reservation> _reservationRepo;
    private readonly IGenericRepository<ReservationRoom> _reservationRoomRepo;
    private readonly IGenericRepository<Room> _roomRepo;
    private readonly IGenericRepository<Guest> _guestRepo;
    private readonly IMapper _mapper;

    public ReservationService(
        IGenericRepository<Reservation> reservationRepo,
        IGenericRepository<ReservationRoom> reservationRoomRepo,
        IGenericRepository<Room> roomRepo,
        IGenericRepository<Guest> guestRepo,
        IMapper mapper)
    {
        _reservationRepo = reservationRepo;
        _reservationRoomRepo = reservationRoomRepo;
        _roomRepo = roomRepo;
        _guestRepo = guestRepo;
        _mapper = mapper;
    }

    public async Task<BaseResponse<ReservationDto>> CreateReservationAsync(int hotelId, CreateReservationDto dto)
    {
        // თარიღების ვალიდაცია
        if (dto.CheckInDate.Date < DateTime.Today)
            return BaseResponse<ReservationDto>.FailureResponse("Check-in თარიღი არ შეიძლება იყოს წარსულში.");
        if (dto.CheckOutDate <= dto.CheckInDate)
            return BaseResponse<ReservationDto>.FailureResponse("Check-out თარიღი უნდა იყოს Check-in-ის შემდეგ.");

        //  სტუმრის არსებობის შემოწმება
        var guest = await _guestRepo.GetByIdAsync(dto.GuestId);
        if (guest == null) return BaseResponse<ReservationDto>.FailureResponse("სტუმარი ვერ მოიძებნა.");

        // ოთახების ვალიდაცია და ხელმისაწვდომობის შემოწმება
        if (!dto.RoomIds.Any()) return BaseResponse<ReservationDto>.FailureResponse("უნდა მიუთითოთ მინიმუმ 1 ოთახი.");

        foreach (var roomId in dto.RoomIds)
        {
            var room = await _roomRepo.GetByIdAsync(roomId);
            if (room == null || room.HotelId != hotelId)
                return BaseResponse<ReservationDto>.FailureResponse($"ოთახი ID: {roomId} არ არსებობს ამ სასტუმროში.");

            // შემოწმება: გადაკვეთა სხვა ჯავშნებთან
            var roomReservations = await _reservationRoomRepo.FindAsync(rr => rr.RoomId == roomId);
            foreach (var rr in roomReservations)
            {
                var existingRes = await _reservationRepo.GetByIdAsync(rr.ReservationId);
                if (existingRes != null &&
                    existingRes.CheckInDate < dto.CheckOutDate &&
                    existingRes.CheckOutDate > dto.CheckInDate) // Overlap Formula
                {
                    return BaseResponse<ReservationDto>.FailureResponse($"ოთახი {room.Name} დაკავებულია მითითებულ თარიღებში.");
                }
            }
        }

        //  ჯავშნის შენახვა
        var reservation = new Reservation
        {
            CheckInDate = dto.CheckInDate,
            CheckOutDate = dto.CheckOutDate,
            GuestId = dto.GuestId
        };
        await _reservationRepo.AddAsync(reservation);
        await _reservationRepo.SaveChangesAsync(); // ვინახავთ რომ ID მივიღოთ

        // ჯავშნისა და ოთახების კავშირის შენახვა (Join Table)
        foreach (var roomId in dto.RoomIds)
        {
            await _reservationRoomRepo.AddAsync(new ReservationRoom { ReservationId = reservation.Id, RoomId = roomId });
        }
        await _reservationRoomRepo.SaveChangesAsync();

        var resultDto = _mapper.Map<ReservationDto>(reservation);
        resultDto.RoomIds = dto.RoomIds;

        return BaseResponse<ReservationDto>.SuccessResponse(resultDto, "ჯავშანი წარმატებით შეიქმნა");
    }

    public async Task<BaseResponse<bool>> UpdateReservationAsync(int hotelId, int reservationId, UpdateReservationDto dto)
    {
        if (dto.CheckInDate.Date < DateTime.Today)
            return BaseResponse<bool>.FailureResponse("Check-in თარიღი არ შეიძლება იყოს წარსულში.");
        if (dto.CheckOutDate <= dto.CheckInDate)
            return BaseResponse<bool>.FailureResponse("Check-out თარიღი უნდა იყოს Check-in-ის შემდეგ.");

        var reservation = await _reservationRepo.GetByIdAsync(reservationId);
        if (reservation == null) return BaseResponse<bool>.FailureResponse("ჯავშანი ვერ მოიძებნა.");

        // ვიღებთ ამ ჯავშნის ოთახებს
        var roomLinks = await _reservationRoomRepo.FindAsync(rr => rr.ReservationId == reservationId);

        // ვამოწმებთ ახალი თარიღები ხომ არ კვეთს სხვა ჯავშნებს იგივე ოთახებში
        foreach (var link in roomLinks)
        {
            var otherReservationsForRoom = await _reservationRoomRepo.FindAsync(rr => rr.RoomId == link.RoomId && rr.ReservationId != reservationId);
            foreach (var otherLink in otherReservationsForRoom)
            {
                var existingRes = await _reservationRepo.GetByIdAsync(otherLink.ReservationId);
                if (existingRes != null &&
                    existingRes.CheckInDate < dto.CheckOutDate &&
                    existingRes.CheckOutDate > dto.CheckInDate) // Overlap Formula
                {
                    return BaseResponse<bool>.FailureResponse($"ახალი თარიღები იკვეთება სხვა ჯავშანთან ამ ოთახისთვის.");
                }
            }
        }

        reservation.CheckInDate = dto.CheckInDate;
        reservation.CheckOutDate = dto.CheckOutDate;

        _reservationRepo.Update(reservation);
        await _reservationRepo.SaveChangesAsync();

        return BaseResponse<bool>.SuccessResponse(true, "ჯავშნის თარიღები განახლდა");
    }

    public async Task<BaseResponse<bool>> DeleteReservationAsync(int hotelId, int reservationId)
    {
        var reservation = await _reservationRepo.GetByIdAsync(reservationId);
        if (reservation == null) return BaseResponse<bool>.FailureResponse("ჯავშანი ვერ მოიძებნა.");

        // ჯერ უნდა წავშალოთ კავშირები ReservationRoom ცხრილიდან
        var links = await _reservationRoomRepo.FindAsync(rr => rr.ReservationId == reservationId);
        foreach (var link in links) _reservationRoomRepo.Delete(link);

        _reservationRepo.Delete(reservation);
        await _reservationRepo.SaveChangesAsync();

        return BaseResponse<bool>.SuccessResponse(true, "ჯავშანი გაუქმდა/წაიშალა");
    }
    public async Task<BaseResponse<IEnumerable<ReservationDto>>> GetReservationsAsync(int hotelId, int? guestId, int? roomId, DateTime? date, bool? isActive)
    {
        //  ჯერ ვპოულობთ ამ სასტუმროს ყველა ოთახს
        var hotelRooms = await _roomRepo.FindAsync(r => r.HotelId == hotelId);
        var hotelRoomIds = hotelRooms.Select(r => r.Id).ToList();

        //  ვპოულობთ ყველა ჯავშნის ID-ს, რომელიც ამ სასტუმროს ოთახებს უკავშირდება
        var roomLinks = await _reservationRoomRepo.FindAsync(rr => hotelRoomIds.Contains(rr.RoomId));
        var validReservationIds = roomLinks.Select(rr => rr.ReservationId).Distinct().ToList();

        // მოგვაქვს მხოლოდ ამ სასტუმროს ჯავშნები
        var reservations = await _reservationRepo.FindAsync(r => validReservationIds.Contains(r.Id));

        // --- ვიწყებთ ფილტრაციას ---
        if (guestId.HasValue)
            reservations = reservations.Where(r => r.GuestId == guestId.Value);

        if (roomId.HasValue)
        {
            var specificRoomLinks = await _reservationRoomRepo.FindAsync(rr => rr.RoomId == roomId.Value);
            var specificResIds = specificRoomLinks.Select(rr => rr.ReservationId).ToList();
            reservations = reservations.Where(r => specificResIds.Contains(r.Id));
        }

        if (date.HasValue)
            reservations = reservations.Where(r => r.CheckInDate <= date.Value && r.CheckOutDate > date.Value);

        if (isActive.HasValue)
        {
            var today = DateTime.Today;
            if (isActive.Value)
                reservations = reservations.Where(r => r.CheckOutDate >= today); // აქტიური/მომავალი
            else
                reservations = reservations.Where(r => r.CheckOutDate < today); // დასრულებული
        }

       
        var dtos = _mapper.Map<IEnumerable<ReservationDto>>(reservations);
        foreach (var dto in dtos)
        {
            dto.RoomIds = roomLinks.Where(rr => rr.ReservationId == dto.Id).Select(rr => rr.RoomId).ToList();
        }

        return BaseResponse<IEnumerable<ReservationDto>>.SuccessResponse(dtos);
    }
}