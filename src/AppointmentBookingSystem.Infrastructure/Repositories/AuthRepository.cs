using AppointmentBookingSystem.Application.Interfaces;
using AppointmentBookingSystem.Domain.Entities;
using AppointmentBookingSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBookingSystem.Infrastructure.Repositories;

public class AuthRepository(AppDbContext appDbContext): IAuthRepository
{
    public async Task<bool> IsUserAlreadyExist(string userEmail)
    {
        // Check if user already exists 
        return await appDbContext.Users.AnyAsync(x => x.Email == userEmail);
    }

    public async Task CreateUserAsync(User user)
    {
        appDbContext.Users.Add(user);
        await appDbContext.SaveChangesAsync();
    }

    public async Task<User> GetUserDetails(string userEmail)
    {
        var userDetails = await appDbContext.Users.FirstOrDefaultAsync(x => x.Email == userEmail);

        return new User()
        {
            Email = userDetails.Email,
            Id = userDetails.Id,
            PasswordHash = userDetails.PasswordHash,
            PasswordSalt = userDetails.PasswordSalt,
            Role = userDetails.Role,
        };
    }
}