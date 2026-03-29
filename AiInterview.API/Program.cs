using AiInterview.API.Data;
using AiInterview.API.Extensions;
using AiInterview.API.Mapping;
using AiInterview.API.Middleware;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Controllers
builder.Services.AddControllers();

// 2. API Explorer
builder.Services.AddEndpointsApiExplorer();

// 3. Swagger with JWT security
builder.Services.AddSwaggerWithJwt();

// 4. Database (EF Core + SQL Server)
builder.Services.AddDatabase(builder.Configuration);

// 5. JWT Authentication + Authorization
builder.Services.AddJwtAuthentication(builder.Configuration);

// 6. AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// 7. FluentValidation
builder.Services.AddValidation();

// 8. AI HTTP Client (Claude)
builder.Services.AddAiClient(builder.Configuration);

// 9. Repositories
builder.Services.AddRepositories();

// 10. Application Services
builder.Services.AddApplicationServices();

// 11. Global Exception Middleware (must be Transient for IMiddleware)
builder.Services.AddTransient<GlobalExceptionMiddleware>();

var app = builder.Build();

// --- Middleware Pipeline ---

// Global exception handler (FIRST — catches all downstream exceptions)
app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    // Auto-migrate on startup in Development
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
