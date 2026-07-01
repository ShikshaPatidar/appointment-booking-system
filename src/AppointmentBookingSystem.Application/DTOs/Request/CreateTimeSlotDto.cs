using System.ComponentModel.DataAnnotations;

namespace AppointmentBookingSystem.DTOs.Request;

public class CreateTimeSlotDto
{
    [Required(ErrorMessage = "DateTime is required")]
    public required DateTime StartTime { get; set; }
    
    [Required(ErrorMessage = "ProviderId is required")]
    public required DateTime EndTime { get; set; }
    
    [Required(ErrorMessage = "ProviderId is required")]
    public required int ProviderId { get; set; }
}