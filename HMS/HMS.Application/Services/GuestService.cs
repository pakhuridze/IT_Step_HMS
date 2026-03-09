using AutoMapper;
using HMS.Application.DTOs.Guest;
using HMS.Application.Interfaces;
using HMS.Application.Models;
using HMS.Domain.Entities;

namespace HMS.Application.Services;

public class GuestService : IGuestService
{
    private readonly IGenericRepository<Guest> _guestRepository;
    private readonly IGenericRepository<Reservation> _reservationRepository;
    private readonly IMapper _mapper;

    public GuestService(
        IGenericRepository<Guest> guestRepository,
        IGenericRepository<Reservation> reservationRepository,
        IMapper mapper)
    {
        _guestRepository = guestRepository;
        _reservationRepository = reservationRepository;
        _mapper = mapper;
    }

    public async Task<BaseResponse<IEnumerable<GuestDto>>> GetAllGuestsAsync()
    {
        var guests = await _guestRepository.GetAllAsync();
        return BaseResponse<IEnumerable<GuestDto>>.SuccessResponse(_mapper.Map<IEnumerable<GuestDto>>(guests));
    }

    public async Task<BaseResponse<GuestDto>> GetGuestByIdAsync(int id)
    {
        var guest = await _guestRepository.GetByIdAsync(id);
        if (guest == null) return BaseResponse<GuestDto>.FailureResponse("სტუმარი ვერ მოიძებნა");

        return BaseResponse<GuestDto>.SuccessResponse(_mapper.Map<GuestDto>(guest));
    }

    public async Task<BaseResponse<bool>> UpdateGuestAsync(int id, UpdateGuestDto dto)
    {
        var guest = await _guestRepository.GetByIdAsync(id);
        if (guest == null) return BaseResponse<bool>.FailureResponse("სტუმარი ვერ მოიძებნა");

        guest.FirstName = dto.FirstName;
        guest.LastName = dto.LastName;
        guest.PhoneNumber = dto.PhoneNumber;

        _guestRepository.Update(guest);
        await _guestRepository.SaveChangesAsync();

        return BaseResponse<bool>.SuccessResponse(true, "სტუმრის მონაცემები განახლდა");
    }

    public async Task<BaseResponse<bool>> DeleteGuestAsync(int id)
    {
        var guest = await _guestRepository.GetByIdAsync(id);
        if (guest == null) return BaseResponse<bool>.FailureResponse("სტუმარი ვერ მოიძებნა");

        // ბიზნეს წესი: წაშლა არ შეიძლება, თუ აქვს აქტიური ან მომავალი ჯავშანი (CheckOutDate >= დღევანდელ დღეს)
        var activeReservations = await _reservationRepository.FindAsync(r =>
            r.GuestId == id && r.CheckOutDate >= DateTime.Today);

        if (activeReservations.Any())
        {
            return BaseResponse<bool>.FailureResponse("სტუმრის წაშლა შეუძლებელია, რადგან მას აქვს აქტიური ან მომავალი ჯავშანი.");
        }

        _guestRepository.Delete(guest);
        await _guestRepository.SaveChangesAsync();

        return BaseResponse<bool>.SuccessResponse(true, "სტუმარი წარმატებით წაიშალა");
    }
}