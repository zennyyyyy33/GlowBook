namespace GlowBook.ViewModels;

public class DayHoursViewModel
{
    public int BusinessHoursId { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public bool IsClosed { get; set; }
    public TimeOnly OpeningTime { get; set; }
    public TimeOnly ClosingTime { get; set; }
}

public class BusinessHoursViewModel
{
    public List<DayHoursViewModel> Days { get; set; } = new();
}