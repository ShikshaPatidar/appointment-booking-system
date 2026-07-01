using AppointmentBookingSystem.DTOs.Request;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AppointmentBookingSystem.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace AppointmentBookingSystem.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class AppointmentsController(IAppointmentService appointmentService) : Controller
{
    [HttpPost("book")]
    public async Task<IActionResult> Book(CreateAppointmentDto dto)
    {
        
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userIdClaim))
            return Unauthorized("Invalid token.");

        var userId = int.Parse(userIdClaim);
        
        var appointmentId = await appointmentService.BookAppointmentAsync(dto, userId);

        return CreatedAtAction(nameof(Book), new
        {
            appointmentId
        });
    }

    [HttpDelete("Cancel")]
    public async Task<IActionResult> Cancel(int appointmentId)
    {
        await appointmentService.CancelAppointmentAsync(appointmentId);
        
        return NoContent();
    }

}