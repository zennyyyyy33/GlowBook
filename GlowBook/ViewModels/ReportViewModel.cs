using GlowBook.Models;

namespace GlowBook.ViewModels;

public class StatusCountRow
{
    public AppointmentStatus Status { get; set; }
    public int Count { get; set; }
}

public class ServiceReportRow
{
    public string ServiceName { get; set; } = string.Empty;
    public int TotalBookings { get; set; }
    public int CompletedBookings { get; set; }
    public decimal Revenue { get; set; }
}

public class WeekdayCountRow
{
    public DayOfWeek Day { get; set; }
    public int Count { get; set; }
}

public class ReportViewModel
{
    public DateOnly? FromDate { get; set; }
    public DateOnly? ToDate { get; set; }

    public int TotalBookings { get; set; }
    public List<StatusCountRow> ByStatus { get; set; } = new();
    public List<ServiceReportRow> ByService { get; set; } = new();
    public List<WeekdayCountRow> ByWeekday { get; set; } = new();

    // Add up the per-service revenue, so the total can never disagree with the table
    public decimal TotalRevenue => ByService.Sum(s => s.Revenue);

    public int CompletedBookings => ByStatus
        .Where(s => s.Status == AppointmentStatus.Completed)
        .Sum(s => s.Count);
}