using AutoMapper;
using HMS.Application.DTOs.Hotel;
using HMS.Application.DTOs.Manager;
using HMS.Application.DTOs.Room; 
using HMS.Domain.Entities;
using HMS.Application.DTOs.Guest;
using HMS.Application.DTOs.Reservation;
namespace HMS.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Hotel Mappings
        CreateMap<Hotel, HotelDto>().ReverseMap();
        CreateMap<CreateHotelDto, Hotel>();

        // Room Mappings
        CreateMap<Room, RoomDto>().ReverseMap();
        CreateMap<CreateRoomDto, Room>();

        CreateMap<Manager, ManagerDto>().ReverseMap();
        CreateMap<CreateManagerDto, Manager>();

        CreateMap<Guest, GuestDto>().ReverseMap();
        CreateMap<UpdateGuestDto, Guest>();

        CreateMap<Reservation, ReservationDto>().ReverseMap();
        CreateMap<CreateReservationDto, Reservation>();
    }
}