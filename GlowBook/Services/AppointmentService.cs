using GlowBook.Data;
using GlowBook.Models;
using Microsoft.EntityFrameworkCore;

namespace GlowBook.Services;

// Returned by BookAsync and CancelAsync so the controller knows what happened
public record BookingResult(bool Succeeded, string? ErrorMessage = null);

public interface IAppointmentService
{
    Task<List<TimeOnly>> GetAvailableStartTimesAsync(int serviceId, DateOnly date);

    Task<BookingResult> BookAsync(string userId, int serviceId, DateOnly date, TimeOnly startTime, string? notes);

    Task<BookingResult> CancelAsync(string userId, int appointmentId);
}

public class AppointmentService : IAppointmentService
{
    // A new slot starts every 30 minutes
    private const int SlotIntervalMinutes = 30;

    // Only one booking can be checked and saved at a time, so two customers
    // clicking at the same moment can't both get the same slot
    private static readonly SemaphoreSlim BookingLock = new(1, 1);

    private readonly ApplicationDbContext _context;

    public AppointmentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<TimeOnly>> GetAvailableStartTimesAsync(int serviceId, DateOnly date)
    {
        var availableTimes = new List<TimeOnly>();

        // Rule: no bookings in the past
        if (date < DateOnly.FromDateTime(DateTime.Today))
        {
            return availableTimes;
        }

        // Rule: the service must exist and be active
        var service = await _context.Services
            .FirstOrDefaultAsync(s => s.ServiceId == serviceId && s.IsActive);
        if (service == null)
        {
            return availableTimes;
        }

        // Rule: the business must be open that day
        var hours = await _context.BusinessHours
            .FirstOrDefaultAsync(b => b.DayOfWeek == date.DayOfWeek);
        if (hours == null || hours.IsClosed)
        {
            return availableTimes;
        }

        // Cancelled and rejected bookings release their time, so we ignore them
        var existingBookings = await _context.Appointments
            .Where(a => a.AppointmentDate == date
                     && a.Status != AppointmentStatus.Cancelled
                     && a.Status != AppointmentStatus.Rejected)
            .ToListAsync();

        var duration = TimeSpan.FromMinutes(service.DurationMinutes);
        var interval = TimeSpan.FromMinutes(SlotIntervalMinutes);
        var closing = hours.ClosingTime.ToTimeSpan();

        for (var start = hours.OpeningTime.ToTimeSpan(); start + duration <= closing; start += interval)
        {
            var slotStart = TimeOnly.FromTimeSpan(start);
            var slotEnd = TimeOnly.FromTimeSpan(start + duration);

            // Rule: if the date is today, skip times that have already passed
            if (date == DateOnly.FromDateTime(DateTime.Today)
                && slotStart <= TimeOnly.FromDateTime(DateTime.Now))
            {
                continue;
            }

            // Rule: no overlapping bookings
            bool overlaps = existingBookings.Any(b =>
                slotStart < b.EndTime && slotEnd > b.StartTime);

            if (!overlaps)
            {
                availableTimes.Add(slotStart);
            }
        }

        return availableTimes;
    }

    public async Task<BookingResult> BookAsync(
        string userId, int serviceId, DateOnly date, TimeOnly startTime, string? notes)
    {
        await BookingLock.WaitAsync();
        try
        {
            var service = await _context.Services
                .FirstOrDefaultAsync(s => s.ServiceId == serviceId && s.IsActive);
            if (service == null)
            {
                return new BookingResult(false, "That service is not available.");
            }

            // Re-run the full availability check on the server. This covers
            // past dates, closed days, opening hours and overlapping bookings.
            var availableTimes = await GetAvailableStartTimesAsync(serviceId, date);
            if (!availableTimes.Contains(startTime))
            {
                return new BookingResult(false,
                    "Sorry, that time is no longer available. Please choose another time.");
            }

            var appointment = new Appointment
            {
                UserId = userId,
                ServiceId = serviceId,
                AppointmentDate = date,
                StartTime = startTime,
                EndTime = startTime.AddMinutes(service.DurationMinutes),
                Status = AppointmentStatus.Pending,
                CustomerNotes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim()
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            return new BookingResult(true);
        }
        finally
        {
            BookingLock.Release();
        }
    }

    public async Task<BookingResult> CancelAsync(string userId, int appointmentId)
    {
        // Filtering by UserId means a customer can never load someone else's booking.
        // If the ID belongs to another customer, we get null, exactly as if it didn't exist.
        var appointment = await _context.Appointments
            .FirstOrDefaultAsync(a => a.AppointmentId == appointmentId && a.UserId == userId);

        if (appointment == null)
        {
            return new BookingResult(false, "That appointment could not be found.");
        }

        if (!IsCancellable(appointment))
        {
            return new BookingResult(false, "This appointment can no longer be cancelled.");
        }

        appointment.Status = AppointmentStatus.Cancelled;
        await _context.SaveChangesAsync();

        return new BookingResult(true);
    }

    // Decides whether an appointment is allowed to be cancelled
    private static bool IsCancellable(Appointment appointment)
    {
        // Only active bookings can be cancelled
        var isActive = appointment.Status == AppointmentStatus.Pending
                    || appointment.Status == AppointmentStatus.Confirmed;

        // TODO 1: build the start of the appointment as a DateTime
        //         hint: appointment.AppointmentDate.ToDateTime(appointment.StartTime)

        // TODO 2: work out the earliest start time that can still be cancelled
        //         hint: DateTime.Now.AddHours(24)

        // TODO 3: return true only if the booking is active AND starts after that time
        return isActive;
    }
}