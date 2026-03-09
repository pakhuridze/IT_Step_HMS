using AutoMapper;
using HMS.Application.DTOs.Hotel;
using HMS.Application.Interfaces;
using HMS.Application.Models;
using HMS.Domain.Entities;

namespace HMS.Application.Services;

public class HotelService : IHotelService
{
    private readonly IGenericRepository<Hotel> _hotelRepository;
    private readonly IGenericRepository<Room> _roomRepository; // ოთახების შესამოწმებლად წაშლის დროს
    private readonly IMapper _mapper;

    public HotelService(IGenericRepository<Hotel> hotelRepository, IGenericRepository<Room> roomRepository, IMapper mapper)
    {
        _hotelRepository = hotelRepository;
        _roomRepository = roomRepository;
        _mapper = mapper;
    }

    // 1. ყველა სასტუმროს წამოღება (ფილტრაციით)
    public async Task<BaseResponse<IEnumerable<HotelDto>>> GetAllHotelsAsync(string? country, string? city, int? rating)
    {
        var hotels = await _hotelRepository.FindAsync(h =>
            (string.IsNullOrEmpty(country) || h.Country == country) &&
            (string.IsNullOrEmpty(city) || h.City == city) &&
            (!rating.HasValue || h.Rating == rating.Value));

        var hotelDtos = _mapper.Map<IEnumerable<HotelDto>>(hotels);
        return BaseResponse<IEnumerable<HotelDto>>.SuccessResponse(hotelDtos);
    }

    // 2. წამოღება ID-ით
    public async Task<BaseResponse<HotelDto>> GetHotelByIdAsync(int id)
    {
        var hotel = await _hotelRepository.GetByIdAsync(id);
        if (hotel == null) return BaseResponse<HotelDto>.FailureResponse("სასტუმრო ვერ მოიძებნა");

        return BaseResponse<HotelDto>.SuccessResponse(_mapper.Map<HotelDto>(hotel));
    }

    // 3. შექმნა
    public async Task<BaseResponse<HotelDto>> CreateHotelAsync(CreateHotelDto dto)
    {
        if (dto.Rating < 1 || dto.Rating > 5)
            return BaseResponse<HotelDto>.FailureResponse("რეიტინგი უნდა იყოს 1-დან 5-მდე");

        var hotel = _mapper.Map<Hotel>(dto);
        await _hotelRepository.AddAsync(hotel);
        await _hotelRepository.SaveChangesAsync();

        return BaseResponse<HotelDto>.SuccessResponse(_mapper.Map<HotelDto>(hotel), "სასტუმრო წარმატებით შეიქმნა");
    }

    // 4. განახლება (სახელი, მისამართი, რეიტინგი)
    public async Task<BaseResponse<bool>> UpdateHotelAsync(int id, CreateHotelDto dto)
    {
        if (dto.Rating < 1 || dto.Rating > 5)
            return BaseResponse<bool>.FailureResponse("რეიტინგი უნდა იყოს 1-დან 5-მდე");

        var hotel = await _hotelRepository.GetByIdAsync(id);
        if (hotel == null) return BaseResponse<bool>.FailureResponse("სასტუმრო ვერ მოიძებნა");

        // ვაახლებთ მონაცემებს
        hotel.Name = dto.Name;
        hotel.Rating = dto.Rating;
        hotel.Country = dto.Country;
        hotel.City = dto.City;
        hotel.Address = dto.Address;

        _hotelRepository.Update(hotel);
        await _hotelRepository.SaveChangesAsync();

        return BaseResponse<bool>.SuccessResponse(true, "სასტუმრო წარმატებით განახლდა");
    }

    // 5. წაშლა (მკაცრი ვალიდაციით)
    public async Task<BaseResponse<bool>> DeleteHotelAsync(int id)
    {
        var hotel = await _hotelRepository.GetByIdAsync(id);
        if (hotel == null) return BaseResponse<bool>.FailureResponse("სასტუმრო ვერ მოიძებნა");

        // ვამოწმებთ, აქვს თუ არა ოთახები (თუ ოთახები აქვს, ჯავშნებიც შეიძლება ჰქონდეს, ამიტომ ვბლოკავთ)
        var hotelRooms = await _roomRepository.FindAsync(r => r.HotelId == id);
        if (hotelRooms.Any())
        {
            return BaseResponse<bool>.FailureResponse("სასტუმროს წაშლა შეუძლებელია, რადგან მასზე მიბმულია ოთახები.");
        }

        _hotelRepository.Delete(hotel);
        await _hotelRepository.SaveChangesAsync();
        return BaseResponse<bool>.SuccessResponse(true, "სასტუმრო წარმატებით წაიშალა");
    }
}