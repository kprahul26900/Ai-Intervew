using System.Text.Json;
using AiInterview.API.DTOs.Answers;
using AiInterview.API.DTOs.Interviews;
using AiInterview.API.DTOs.Users;
using AiInterview.API.Entities;
using AutoMapper;

namespace AiInterview.API.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserProfileResponseDto>()
            .ForMember(dest => dest.TotalInterviews, opt => opt.Ignore())
            .ForMember(dest => dest.AverageScore, opt => opt.Ignore());

        CreateMap<Interview, InterviewSummaryDto>()
            .ForMember(dest => dest.IsCompleted, opt => opt.MapFrom(src => src.CompletedAt.HasValue))
            .ForMember(dest => dest.TotalQuestions, opt => opt.MapFrom(src => src.Questions.Count))
            .ForMember(dest => dest.AnsweredQuestions, opt => opt.MapFrom(src => src.Questions.Count(q => q.Answer != null)))
            .ForMember(dest => dest.AverageScore, opt => opt.MapFrom(src =>
                src.Questions.Any(q => q.Answer != null)
                    ? (double?)src.Questions.Where(q => q.Answer != null).Average(q => q.Answer!.Score)
                    : null));

        CreateMap<Interview, InterviewDetailDto>()
            .ForMember(dest => dest.IsCompleted, opt => opt.MapFrom(src => src.CompletedAt.HasValue));

        CreateMap<Question, QuestionDto>();

        CreateMap<Answer, AnswerDetailDto>()
            .ForMember(dest => dest.Strengths, opt => opt.MapFrom(src =>
                JsonSerializer.Deserialize<List<string>>(src.Strengths, (JsonSerializerOptions?)null) ?? new()))
            .ForMember(dest => dest.Weaknesses, opt => opt.MapFrom(src =>
                JsonSerializer.Deserialize<List<string>>(src.Weaknesses, (JsonSerializerOptions?)null) ?? new()))
            .ForMember(dest => dest.Improvements, opt => opt.MapFrom(src =>
                JsonSerializer.Deserialize<List<string>>(src.Improvements, (JsonSerializerOptions?)null) ?? new()));
    }
}
