using System.Security.Cryptography;
using AppointmentBookingSystem.Application.Interfaces;
using AppointmentBookingSystem.Application.Services.Interfaces;
using AppointmentBookingSystem.Domain.Entities;
using AppointmentBookingSystem.DTOs.Request;

namespace AppointmentBookingSystem.Application.Services;

public class AuthService(IAuthRepository authRepository, IJwtTokenGenerator jwtTokenGenerator) : IAuthService
{
    public async Task RegisterAsync(RegistrationDto dto)
    {
        // Check if user already exists 
        if (await authRepository.IsUserAlreadyExist(dto.Email))
        {
            throw new InvalidOperationException("Email is already registered");
        }

        using var hmac = new HMACSHA256();

        var user = new User()
        {
            Email = dto.Email,
            PasswordSalt = hmac.Key,
            PasswordHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(dto.Password))
        };
        await authRepository.CreateUserAsync(user);
    }

    public async Task<string> LoginAsync(LoginDto dto)
    {

        var userDetails = await authRepository.GetUserDetails(dto.EmailId);
        
        if (userDetails == null)
            throw new InvalidOperationException("User not found");
        
        using var hmac = new HMACSHA256(userDetails.PasswordSalt);
        var hashedPassword = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(dto.Password));

        if (!hashedPassword.SequenceEqual(userDetails.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid credentials");
        }
        return  jwtTokenGenerator.GenerateToken(userDetails);
    }
}