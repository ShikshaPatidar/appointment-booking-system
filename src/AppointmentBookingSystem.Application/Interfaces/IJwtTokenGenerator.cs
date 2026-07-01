using AppointmentBookingSystem.Domain.Entities;

namespace AppointmentBookingSystem.Application.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}