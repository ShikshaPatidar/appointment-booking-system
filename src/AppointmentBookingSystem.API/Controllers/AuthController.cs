using AppointmentBookingSystem.Application.Services.Interfaces;
using AppointmentBookingSystem.DTOs.Request;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentBookingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService) : ControllerBase
{

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegistrationDto registrationDto)
    {
        await authService.RegisterAsync(registrationDto);
        return Ok();
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto loginDto)
    {
        var token = await authService.LoginAsync(loginDto);
        
        return Ok(token);
    }
}