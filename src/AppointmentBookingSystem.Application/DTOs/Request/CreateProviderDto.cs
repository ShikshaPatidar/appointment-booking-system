using System.ComponentModel.DataAnnotations;

namespace AppointmentBookingSystem.DTOs.Request;

public class CreateProviderDto
{
    [Required(ErrorMessage = "Name is required")]
    public required string Name { get; set; }
}