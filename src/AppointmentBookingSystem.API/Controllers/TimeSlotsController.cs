using AppointmentBookingSystem.Application.Services.Interfaces;
using AppointmentBookingSystem.DTOs.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentBookingSystem.API.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/[controller]")]
public class TimeSlotsController(ITimeSlotService timeSlotService)
    : ControllerBase
{
    
[HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var timeslots = await timeSlotService.GetAllTimeSlots();
        
        return Ok(timeslots);
    }

    [HttpPost]
    public async Task<IActionResult> CreateTimeSlot(CreateTimeSlotDto dto)
    {
        var timeslot = await timeSlotService.CreateTimeSlotAsync(dto);

        return CreatedAtAction(nameof(GetAll), timeslot);
    }
}