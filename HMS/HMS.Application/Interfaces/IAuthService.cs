using HMS.Application.DTOs.Auth;
using HMS.Application.Models;

namespace HMS.Application.Interfaces;

public interface IAuthService
{
    Task<BaseResponse<string>> RegisterAsync(RegisterDto dto);
    Task<BaseResponse<string>> LoginAsync(LoginDto dto);
}