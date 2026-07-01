using AppointmentBookingSystem.Domain.Entities;

namespace AppointmentBookingSystem.Application.Interfaces;

public interface IAuthRepository
{
    Task<bool> IsUserAlreadyExist(string userEmail);
    
    Task CreateUserAsync(User user);
    Task<User> GetUserDetails(string userEmail);
}