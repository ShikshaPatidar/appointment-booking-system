namespace AppointmentBookingSystem.Application.Models;

public class TimeSlotValidationResult
{
    public bool ProviderExists { get; init; }
    public bool HasOverlap { get; init; }
}