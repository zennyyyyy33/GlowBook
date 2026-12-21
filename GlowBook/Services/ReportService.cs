using GlowBook.Data;
using GlowBook.Models;
using GlowBook.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace GlowBook.Services;

public interface IReportService
{
    Task<ReportViewModel> GetReportAsync(DateOnly? fromDate, DateOnly? toDate);
}

public class ReportService : IReportService
{
    private readonly ApplicationDbContext _context;

    public ReportService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ReportViewModel> GetReportAsync(DateOnly? fromDate, DateOnly? toDate)
    {
        var appointments = await _context.Appointments
            .Include(a => a.Service)
            .ToListAsync();

        // Each date filter only applies when the admin filled it in.
        // "On or after" and "on or before", so both end dates are included.
        if (fromDate.HasValue)
        {
            appointments = appointments
                .Where(a => a.AppointmentDate >= fromDate.Value)
                .ToList();
        }

        if (toDate.HasValue)
        {
            appointments = appointments
                .Where(a => a.AppointmentDate <= toDate.Value)
                .ToList();
        }

        // One row per status, including statuses with 0 bookings, so the table is always complete
        var byStatus = Enum.GetValues<AppointmentStatus>()
            .Select(status => new StatusCountRow
            {
                Status = status,
                Count = appointments.Count(a => a.Status == status)
            })
            .ToList();

        var byService = appointments
            .GroupBy(a => a.ServiceId)
            .Select(group =>
            {
                var completed = group.Where(a => a.Status == AppointmentStatus.Completed).ToList();
                var service = group.First().Service;

                // Revenue only counts completed bookings: a pending or cancelled
                // booking hasn't earned anything yet
                var revenue = completed.Count * (service?.Price ?? 0m);

                return new ServiceReportRow
                {
                    ServiceName = service?.Name ?? "(deleted service)",
                    TotalBookings = group.Count(),
                    CompletedBookings = completed.Count,
                    Revenue = revenue
                };
            })
            .OrderByDescending(row => row.TotalBookings)
            .ToList();

        // Monday first, Sunday last
        var weekdays = new[]
        {
            DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday,
            DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday
        };

        var byWeekday = weekdays
            .Select(day => new WeekdayCountRow
            {
                Day = day,
                Count = appointments.Count(a => a.AppointmentDate.DayOfWeek == day)
            })
            .ToList();

        return new ReportViewModel
        {
            FromDate = fromDate,
            ToDate = toDate,
            TotalBookings = appointments.Count,
            ByStatus = byStatus,
            ByService = byService,
            ByWeekday = byWeekday
        };
    }
}