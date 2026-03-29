using System.Text;
using AiInterview.API.Configuration;
using AiInterview.API.Data;
using AiInterview.API.Helpers;
using AiInterview.API.Interfaces.Repositories;
using AiInterview.API.Interfaces.Services;
using AiInterview.API.Repositories;
using AiInterview.API.Services;
using AiInterview.API.Validators;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace AiInterview.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(config.GetConnectionString("DefaultConnection")));
        return services;
    }

    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration config)
    {
        var jwtSettings = config.GetSection("JwtSettings").Get<JwtSettings>()!;

        if (jwtSettings.SecretKey.Length < 32)
            throw new InvalidOperationException("JWT SecretKey must be at least 32 characters.");

        services.Configure<JwtSettings>(config.GetSection("JwtSettings"));

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSettings.Issuer,
                ValidAudience = jwtSettings.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
                ClockSkew = TimeSpan.Zero
            };
        });

        services.AddAuthorization();
        return services;
    }

    public static IServiceCollection AddSwaggerWithJwt(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "AI Interview API",
                Version = "v1",
                Description = "Production-ready AI Interview SaaS backend with Claude AI integration."
            });

            var securityScheme = new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Enter your JWT token (without 'Bearer ' prefix)"
            };

            options.AddSecurityDefinition("Bearer", securityScheme);

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                    },
                    Array.Empty<string>()
                }
            });
        });

        return services;
    }

    public static IServiceCollection AddAiClient(this IServiceCollection services, IConfiguration config)
    {
        var aiSettings = config.GetSection("AiSettings").Get<AiSettings>()!;
        services.Configure<AiSettings>(config.GetSection("AiSettings"));

        // Claude client
        services.AddHttpClient("AiClient", client =>
        {
            client.BaseAddress = new Uri(aiSettings.BaseUrl);
            client.DefaultRequestHeaders.Add("x-api-key", aiSettings.ApiKey);
            client.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");
            client.Timeout = TimeSpan.FromSeconds(60);
        });

        // OpenAI client
        var openAiSettings = config.GetSection("OpenAiSettings").Get<OpenAiClientSettings>();
        if (openAiSettings != null)
        {
            services.AddHttpClient("OpenAiClient", client =>
            {
                client.BaseAddress = new Uri(openAiSettings.BaseUrl);
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {openAiSettings.ApiKey}");
                client.Timeout = TimeSpan.FromSeconds(60);
            });
        }

        return services;
    }

    public static IServiceCollection AddValidation(this IServiceCollection services)
    {
        services.AddFluentValidationAutoValidation();
        services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();
        return services;
    }

    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IInterviewRepository, InterviewRepository>();
        services.AddScoped<IQuestionRepository, QuestionRepository>();
        services.AddScoped<IAnswerRepository, AnswerRepository>();
        return services;
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IInterviewService, InterviewService>();
        services.AddScoped<IAiService, AiService>();
        services.AddScoped<IAIService, OpenAiInterviewService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<JwtTokenHelper>();
        return services;
    }
}
