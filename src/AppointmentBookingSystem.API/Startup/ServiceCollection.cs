using AppointmentBookingSystem.Application.Interfaces;
using AppointmentBookingSystem.Application.Services;
using AppointmentBookingSystem.Application.Services.Interfaces;
using AppointmentBookingSystem.Infrastructure.Auth;
using AppointmentBookingSystem.Infrastructure.Repositories;

namespace AppointmentBookingSystem.API.Startup;

public static class ServiceCollection
{
    public static void ConfigureServices(this IServiceCollection services)
    {
        // Register services

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ITimeSlotService, TimeSlotService>();
        services.AddScoped<IAppointmentService, AppointmentService>();
        services.AddScoped<IProviderService, ProviderService>();

        // Register repositories 
        services.AddScoped<IAppointmentRepository, AppointmentRepository>();
        services.AddScoped<IAuthRepository, AuthRepository>();
        services.AddScoped<IProvidersRepository, ProvidersRepository>();
        services.AddScoped<ITimeSlotsRepository, TimeSlotsRepository>();
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
    }
}