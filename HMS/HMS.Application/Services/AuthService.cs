using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HMS.Application.DTOs.Auth;
using HMS.Application.Interfaces;
using HMS.Application.Models;
using HMS.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace HMS.Application.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IConfiguration _configuration;
    private readonly IGenericRepository<Guest> _guestRepository;

    public AuthService(
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IConfiguration configuration,
        IGenericRepository<Guest> guestRepository)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _configuration = configuration;
        _guestRepository = guestRepository;
    }

    public async Task<BaseResponse<string>> RegisterAsync(RegisterDto dto)
    {
        // 1. ვამოწმებთ არსებობს თუ არა უკვე ეს PersonalNumber ან PhoneNumber
        var existingGuests = await _guestRepository.FindAsync(g => g.PersonalNumber == dto.PersonalNumber || g.PhoneNumber == dto.PhoneNumber);
        if (existingGuests.Any())
            return BaseResponse<string>.FailureResponse("მომხმარებელი ასეთი პირადი ნომრით ან ტელეფონით უკვე არსებობს.");

        // 2. ვქმნით Identity User-ს (სისტემაში შესასვლელად)
        var user = new IdentityUser { UserName = dto.Email, Email = dto.Email, PhoneNumber = dto.PhoneNumber };
        var result = await _userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
            return BaseResponse<string>.FailureResponse(string.Join(", ", result.Errors.Select(e => e.Description)));

        // 3. ვქმნით და ვანიჭებთ როლს "Guest" (თუ არ არსებობს, შევქმნით)
        if (!await _roleManager.RoleExistsAsync("Guest"))
            await _roleManager.CreateAsync(new IdentityRole("Guest"));

        await _userManager.AddToRoleAsync(user, "Guest");

        // 4. ვქმნით ჩანაწერს Guest ცხრილში (ბიზნეს ლოგიკისთვის)
        var guest = new Guest
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            PersonalNumber = dto.PersonalNumber,
            PhoneNumber = dto.PhoneNumber
        };

        await _guestRepository.AddAsync(guest);
        await _guestRepository.SaveChangesAsync();

        return BaseResponse<string>.SuccessResponse(string.Empty, "რეგისტრაცია წარმატებით დასრულდა");
    }

    public async Task<BaseResponse<string>> LoginAsync(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
            return BaseResponse<string>.FailureResponse("არასწორი ელ.ფოსტა ან პაროლი");

        var userRoles = await _userManager.GetRolesAsync(user);

        // JWT ტოკენის შექმნა
        var authClaims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.UserName!),
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };

        foreach (var userRole in userRoles)
        {
            authClaims.Add(new Claim(ClaimTypes.Role, userRole));
        }

        var jwtSettings = _configuration.GetSection("JwtSettings");
        var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Secret"]!));

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            expires: DateTime.Now.AddMinutes(Convert.ToDouble(jwtSettings["ExpiryMinutes"])),
            claims: authClaims,
            signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
        );

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
        return BaseResponse<string>.SuccessResponse(tokenString, "ავტორიზაცია წარმატებულია");
    }
}