using System.ComponentModel.DataAnnotations;

namespace AppointmentBookingSystem.DTOs.Request;


public class CreateAppointmentDto
{

    [Required(ErrorMessage = "TimeSlotId is required")]
    [Range(1, int.MaxValue, ErrorMessage = "TimeSlotId must be greater than 0.")]
    public int TimeSlotId { get; set; }
}
