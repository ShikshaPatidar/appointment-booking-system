using AppointmentBookingSystem.Application.Services.Interfaces;
using AppointmentBookingSystem.DTOs.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentBookingSystem.API.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/[controller]")]
public class ProvidersController(IProviderService providerService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateProviderDto createProviderDto)
    {

        await providerService.CreateProviderAsync(createProviderDto.Name);
        
        return Ok();
    }
}