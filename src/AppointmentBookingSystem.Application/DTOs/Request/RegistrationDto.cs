using System.ComponentModel.DataAnnotations;

namespace AppointmentBookingSystem.DTOs.Request;

public class RegistrationDto
{
    
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    [MinLength(8)]
    public string Password { get; set; } = null!;

}