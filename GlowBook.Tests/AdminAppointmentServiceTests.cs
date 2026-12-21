using GlowBook.Models;
using GlowBook.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GlowBook.Tests;

public class AdminAppointmentServiceTests : IDisposable
{
    private readonly TestDatabase _db = new();
    private readonly AdminAppointmentService _service;

    public AdminAppointmentServiceTests()
    {
        _service = new AdminAppointmentService(_db.Context);
    }

    public void Dispose() => _db.Dispose();

    [Theory]
    [InlineData(AppointmentStatus.Pending, AppointmentStatus.Confirmed, true)]
    [InlineData(AppointmentStatus.Pending, AppointmentStatus.Rejected, true)]
    [InlineData(AppointmentStatus.Pending, AppointmentStatus.Completed, false)]
    [InlineData(AppointmentStatus.Confirmed, AppointmentStatus.Completed, true)]
    [InlineData(AppointmentStatus.Confirmed, AppointmentStatus.Cancelled, true)]
    [InlineData(AppointmentStatus.Confirmed, AppointmentStatus.Pending, false)]
    [InlineData(AppointmentStatus.Rejected, AppointmentStatus.Confirmed, false)]
    [InlineData(AppointmentStatus.Cancelled, AppointmentStatus.Confirmed, false)]
    [InlineData(AppointmentStatus.Completed, AppointmentStatus.Cancelled, false)]
    public async Task UpdateStatus_OnlyAllowsValidChanges(AppointmentStatus from, AppointmentStatus to, bool allowed)
    {
        var appointment = new Appointment
        {
            UserId = _db.UserId,
            ServiceId = _db.FacialId,
            AppointmentDate = TestDatabase.NextWeekday(DayOfWeek.Monday),
            StartTime = new TimeOnly(10, 0),
            EndTime = new TimeOnly(11, 0),
            Status = from
        };
        _db.Context.Appointments.Add(appointment);
        await _db.Context.SaveChangesAsync();

        var result = await _service.UpdateStatusAsync(appointment.AppointmentId, to);

        Assert.Equal(allowed, result.Succeeded);

        var saved = await _db.Context.Appointments.AsNoTracking().SingleAsync();
        Assert.Equal(allowed ? to : from, saved.Status);
    }
}