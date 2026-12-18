using GlowBook.Data;
using GlowBook.Models;
using Microsoft.EntityFrameworkCore;

namespace GlowBook.Services;

public interface IAdminAppointmentService
{
    Task<List<Appointment>> GetAllAsync();

    Task<BookingResult> UpdateStatusAsync(int appointmentId, AppointmentStatus newStatus);
}

public class AdminAppointmentService : IAdminAppointmentService
{
    private readonly ApplicationDbContext _context;

    public AdminAppointmentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Appointment>> GetAllAsync()
    {
        var appointments = await _context.Appointments
            .Include(a => a.Service)
            .Include(a => a.User)
            .ToListAsync();

        // Newest dates first, then latest time first. We sort in memory because
        // SQLite stores dates and times as text.
        return appointments
            .OrderByDescending(a => a.AppointmentDate)
            .ThenByDescending(a => a.StartTime)
            .ToList();
    }

    public async Task<BookingResult> UpdateStatusAsync(int appointmentId, AppointmentStatus newStatus)
    {
        var appointment = await _context.Appointments
            .FirstOrDefaultAsync(a => a.AppointmentId == appointmentId);

        if (appointment == null)
        {
            return new BookingResult(false, "That appointment could not be found.");
        }

        if (!CanChangeStatus(appointment.Status, newStatus))
        {
            return new BookingResult(false,
                $"A {appointment.Status} appointment cannot be changed to {newStatus}.");
        }

        appointment.Status = newStatus;
        await _context.SaveChangesAsync();

        return new BookingResult(true);
    }

    // Decides which status changes are allowed
    private static bool CanChangeStatus(AppointmentStatus from, AppointmentStatus to)
    {
        return from switch
        {
            // A new request can be approved or turned down
            AppointmentStatus.Pending => to == AppointmentStatus.Confirmed
                                      || to == AppointmentStatus.Rejected,

            // A confirmed booking can be finished or called off
            AppointmentStatus.Confirmed => to == AppointmentStatus.Completed
                                        || to == AppointmentStatus.Cancelled,

            // Rejected, Cancelled and Completed are final, so nothing can change them
            _ => false
        };
    }
}