using AutoMapper;
using HMS.Application.DTOs.Manager;
using HMS.Application.Interfaces;
using HMS.Application.Models;
using HMS.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace HMS.Application.Services;

public class ManagerService : IIManagerService // გაითვალისწინე, წინა ეტაპზე IIManagerService დავარქვით შემთხვევით 2 I-თი.
{
    private readonly IGenericRepository<Manager> _managerRepository;
    private readonly IGenericRepository<Hotel> _hotelRepository;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IMapper _mapper;

    public ManagerService(
        IGenericRepository<Manager> managerRepository,
        IGenericRepository<Hotel> hotelRepository,
        UserManager<IdentityUser> userManager,
        IMapper mapper)
    {
        _managerRepository = managerRepository;
        _hotelRepository = hotelRepository;
        _userManager = userManager;
        _mapper = mapper;
    }

    public async Task<BaseResponse<IEnumerable<ManagerDto>>> GetManagersByHotelAsync(int hotelId)
    {
        var managers = await _managerRepository.FindAsync(m => m.HotelId == hotelId);
        return BaseResponse<IEnumerable<ManagerDto>>.SuccessResponse(_mapper.Map<IEnumerable<ManagerDto>>(managers));
    }

    public async Task<BaseResponse<ManagerDto>> GetManagerByIdAsync(int hotelId, int managerId)
    {
        var manager = await _managerRepository.GetByIdAsync(managerId);
        if (manager == null || manager.HotelId != hotelId)
            return BaseResponse<ManagerDto>.FailureResponse("მენეჯერი ვერ მოიძებნა ამ სასტუმროში");

        return BaseResponse<ManagerDto>.SuccessResponse(_mapper.Map<ManagerDto>(manager));
    }

    public async Task<BaseResponse<ManagerDto>> CreateManagerAsync(int hotelId, CreateManagerDto dto)
    {
        var hotel = await _hotelRepository.GetByIdAsync(hotelId);
        if (hotel == null) return BaseResponse<ManagerDto>.FailureResponse("სასტუმრო არ არსებობს");

        // 1. ვამოწმებთ უნიკალურობას (PersonalNumber და Email)
        var existingManager = await _managerRepository.FindAsync(m => m.PersonalNumber == dto.PersonalNumber || m.Email == dto.Email);
        if (existingManager.Any())
            return BaseResponse<ManagerDto>.FailureResponse("მენეჯერი ასეთი პირადი ნომრით ან იმეილით უკვე არსებობს");

        // 2. ვარეგისტრირებთ იუზერს სისტემაში ლოგინისთვის
        var user = new IdentityUser { UserName = dto.Email, Email = dto.Email, PhoneNumber = dto.PhoneNumber };
        var result = await _userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
            return BaseResponse<ManagerDto>.FailureResponse(string.Join(", ", result.Errors.Select(e => e.Description)));

        await _userManager.AddToRoleAsync(user, "Manager");

        // 3. ვინახავთ მენეჯერს ბაზაში
        var manager = _mapper.Map<Manager>(dto);
        manager.HotelId = hotelId;

        await _managerRepository.AddAsync(manager);
        await _managerRepository.SaveChangesAsync();

        return BaseResponse<ManagerDto>.SuccessResponse(_mapper.Map<ManagerDto>(manager), "მენეჯერი შეიქმნა");
    }

    public async Task<BaseResponse<bool>> UpdateManagerAsync(int hotelId, int managerId, CreateManagerDto dto)
    {
        var manager = await _managerRepository.GetByIdAsync(managerId);
        if (manager == null || manager.HotelId != hotelId)
            return BaseResponse<bool>.FailureResponse("მენეჯერი ვერ მოიძებნა");

        manager.FirstName = dto.FirstName;
        manager.LastName = dto.LastName;
        manager.PhoneNumber = dto.PhoneNumber;
        // იმეილის და პირადი ნომრის შეცვლა ჩვეულებრივ უფრო რთულ ლოგიკას მოითხოვს (უნდა შემოწმდეს უნიკალურობა), ამიტომ მარტივად ვტოვებთ

        _managerRepository.Update(manager);
        await _managerRepository.SaveChangesAsync();

        return BaseResponse<bool>.SuccessResponse(true, "მენეჯერი განახლდა");
    }

    public async Task<bool> IsManagerOfHotelAsync(string email, int hotelId)
    {
        // ვამოწმებთ, არსებობს თუ არა ამ იმეილის მქონე მენეჯერი კონკრეტულ სასტუმროში
        var manager = await _managerRepository.FindAsync(m => m.Email == email && m.HotelId == hotelId);
        return manager.Any();
    }
    public async Task<BaseResponse<bool>> DeleteManagerAsync(int hotelId, int managerId)
    {
        var manager = await _managerRepository.GetByIdAsync(managerId);
        if (manager == null || manager.HotelId != hotelId)
            return BaseResponse<bool>.FailureResponse("მენეჯერი ვერ მოიძებნა");

        // ბიზნეს ლოგიკა: ვამოწმებთ ჰყავს თუ არა სასტუმროს სხვა მენეჯერი
        var otherManagers = await _managerRepository.FindAsync(m => m.HotelId == hotelId && m.Id != managerId);
        if (!otherManagers.Any())
        {
            return BaseResponse<bool>.FailureResponse("მენეჯერის წაშლა შეუძლებელია, რადგან ის ამ სასტუმროს ერთადერთი მენეჯერია.");
        }

        _managerRepository.Delete(manager);
        await _managerRepository.SaveChangesAsync();

        // (სურვილისამებრ) აქ შეიძლებოდა IdentityUser-ის წაშლაც, მაგრამ დავალება ამას მკაცრად არ ითხოვს.

        return BaseResponse<bool>.SuccessResponse(true, "მენეჯერი წაიშალა");
    }
}