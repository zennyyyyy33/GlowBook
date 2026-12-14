namespace GlowBook.Models;

public class BusinessHours
{
    public int BusinessHoursId { get; set; }

    public DayOfWeek DayOfWeek { get; set; }

    public TimeOnly OpeningTime { get; set; }

    public TimeOnly ClosingTime { get; set; }

    public bool IsClosed { get; set; }
}