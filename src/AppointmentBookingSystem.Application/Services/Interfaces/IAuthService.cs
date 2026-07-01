using AppointmentBookingSystem.DTOs.Request;

namespace AppointmentBookingSystem.Application.Services.Interfaces;

public interface IAuthService
{
    Task RegisterAsync(RegistrationDto dto);

    Task<string> LoginAsync(LoginDto dto);
}