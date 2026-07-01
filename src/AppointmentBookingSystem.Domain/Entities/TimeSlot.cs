namespace AppointmentBookingSystem.Domain.Entities;

public class TimeSlot
{
    public int TimeSlotId { get; set; }

    public DateTime StartTime { get; set; }
    
    public DateTime EndTime { get; set; }
    
    public bool IsBooked { get; set; }
    
    public int ProviderId { get; set; }
    
    public Provider Provider { get; set; } = null;
}