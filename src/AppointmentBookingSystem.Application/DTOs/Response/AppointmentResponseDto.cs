namespace AppointmentBookingSystem.DTOs.Response;

public class AppointmentResponseDto
{

    public int AppointmentId { get; set; }
    public int TimeSlotId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }

}