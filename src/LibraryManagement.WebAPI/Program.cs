using AutoMapper;
using FluentValidation;
using FluentValidation.AspNetCore;
using LibraryManagement.Application;
using LibraryManagement.Application.DTOs;
using LibraryManagement.Application.Mapping;
using LibraryManagement.Application.Services;
using LibraryManagement.Application.Services.Interfaces;
using LibraryManagement.Application.Validation;
using LibraryManagement.Domain.Interfaces;
using LibraryManagement.Infrastructure.Persistence;
using LibraryManagement.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.WebApi.Middleware;
using LibraryManagement.WebApi.Hubs;

var builder = WebApplication.CreateBuilder(args);

// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Controllers
builder.Services.AddControllers();

// EF Core DbContext
builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// DI for Repository/UoW
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// AutoMapper
builder.Services.AddAutoMapper(typeof(AssemblyMarker), typeof(DomainProfile));

// FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<StudentValidator>();

// Application Services
builder.Services.AddScoped<IBaseService<StudentDto>, StudentService>();
builder.Services.AddScoped<IBaseService<ClassDto>, ClassService>();

// CORS
const string CorsPolicyName = "DefaultCors";
builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicyName, policy =>
    {
        var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
        policy.WithOrigins(origins)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// JWT (stub for future configuration)
// builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//     .AddJwtBearer(options => { /* ... */ });

// Exception handling middleware
builder.Services.AddTransient<ExceptionHandlingMiddleware>();

var app = builder.Build();

// Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(CorsPolicyName);
app.UseMiddleware<ExceptionHandlingMiddleware>();

// app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// SignalR hub (comentado até as integrações futuras)
// app.MapHub<NotificationHub>("/hubs/notifications");

app.Run();
