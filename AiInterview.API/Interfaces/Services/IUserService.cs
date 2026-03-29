using AiInterview.API.DTOs.Users;

namespace AiInterview.API.Interfaces.Services;

public interface IUserService
{
    Task<UserProfileResponseDto> GetProfileAsync(Guid userId);
    Task<UserProfileResponseDto> UpdateProfileAsync(Guid userId, UpdateProfileRequestDto request);
}
