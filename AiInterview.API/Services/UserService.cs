using AiInterview.API.DTOs.Users;
using AiInterview.API.Interfaces.Repositories;
using AiInterview.API.Interfaces.Services;

namespace AiInterview.API.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IInterviewRepository _interviewRepository;

    public UserService(IUserRepository userRepository, IInterviewRepository interviewRepository)
    {
        _userRepository = userRepository;
        _interviewRepository = interviewRepository;
    }

    public async Task<UserProfileResponseDto> GetProfileAsync(Guid userId)
    {
        var user = await _userRepository.GetByIdAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");

        var interviews = await _interviewRepository.GetByUserIdAsync(userId);

        var allAnswers = interviews
            .SelectMany(i => i.Questions)
            .Where(q => q.Answer != null)
            .Select(q => q.Answer!)
            .ToList();

        var avgScore = allAnswers.Count > 0 ? allAnswers.Average(a => a.Score) : 0;

        return new UserProfileResponseDto
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Role = user.Role,
            CreatedAt = user.CreatedAt,
            TotalInterviews = interviews.Count,
            AverageScore = Math.Round(avgScore, 2)
        };
    }

    public async Task<UserProfileResponseDto> UpdateProfileAsync(Guid userId, UpdateProfileRequestDto request)
    {
        var user = await _userRepository.GetByIdAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");

        user.FirstName = request.FirstName;
        user.LastName = request.LastName;

        await _userRepository.UpdateAsync(user);

        return await GetProfileAsync(userId);
    }
}
