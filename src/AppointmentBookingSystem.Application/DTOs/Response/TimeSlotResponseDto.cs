namespace AppointmentBookingSystem.DTOs.Response;

public class TimeSlotResponseDto
{
    public int Id { get; set; }    
    public DateTime StartTime { get; set; }    
    public DateTime EndTime { get; set; }    
    public bool IsBooked { get; set; }
}