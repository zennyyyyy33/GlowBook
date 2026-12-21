using GlowBook.Models;
using GlowBook.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GlowBook.Tests;

public class AppointmentServiceTests : IDisposable
{
    private readonly TestDatabase _db = new();
    private readonly AppointmentService _service;

    public AppointmentServiceTests()
    {
        _service = new AppointmentService(_db.Context);
    }

    public void Dispose() => _db.Dispose();

    // Puts a booking straight into the database, bypassing the service
    private async Task AddBookingAsync(DateOnly date, TimeOnly start, TimeOnly end, AppointmentStatus status)
    {
        _db.Context.Appointments.Add(new Appointment
        {
            UserId = _db.UserId,
            ServiceId = _db.FacialId,
            AppointmentDate = date,
            StartTime = start,
            EndTime = end,
            Status = status
        });

        await _db.Context.SaveChangesAsync();
    }

    // ----- Availability -----

    [Fact]
    public async Task Availability_IsEmpty_ForDatesInThePast()
    {
        var yesterday = DateOnly.FromDateTime(DateTime.Today).AddDays(-1);

        var times = await _service.GetAvailableStartTimesAsync(_db.FacialId, yesterday);

        Assert.Empty(times);
    }

    [Fact]
    public async Task Availability_IsEmpty_OnClosedDays()
    {
        var sunday = TestDatabase.NextWeekday(DayOfWeek.Sunday);

        var times = await _service.GetAvailableStartTimesAsync(_db.FacialId, sunday);

        Assert.Empty(times);
    }

    [Fact]
    public async Task Availability_StartsAtOpeningTime_AndLastSlotFinishesByClosingTime()
    {
        var monday = TestDatabase.NextWeekday(DayOfWeek.Monday);

        var times = await _service.GetAvailableStartTimesAsync(_db.FacialId, monday);

        Assert.Equal(new TimeOnly(9, 0), times.First());
        // A 60-minute service starting at 16:30 would finish after the 17:00 closing time
        Assert.Equal(new TimeOnly(16, 0), times.Last());
    }

    [Fact]
    public async Task Availability_HidesSlotsThatOverlapAnExistingBooking()
    {
        var monday = TestDatabase.NextWeekday(DayOfWeek.Monday);
        await AddBookingAsync(monday, new TimeOnly(10, 0), new TimeOnly(11, 0), AppointmentStatus.Pending);

        var times = await _service.GetAvailableStartTimesAsync(_db.FacialId, monday);

        Assert.Contains(new TimeOnly(9, 0), times);        // ends exactly at 10:00, so it is allowed
        Assert.DoesNotContain(new TimeOnly(9, 30), times);  // would run into the 10:00 booking
        Assert.DoesNotContain(new TimeOnly(10, 0), times);
        Assert.DoesNotContain(new TimeOnly(10, 30), times);
        Assert.Contains(new TimeOnly(11, 0), times);        // starts exactly when the booking ends
    }

    [Fact]
    public async Task Availability_CancelledBookingsReleaseTheirTime()
    {
        var monday = TestDatabase.NextWeekday(DayOfWeek.Monday);
        await AddBookingAsync(monday, new TimeOnly(10, 0), new TimeOnly(11, 0), AppointmentStatus.Cancelled);

        var times = await _service.GetAvailableStartTimesAsync(_db.FacialId, monday);

        Assert.Contains(new TimeOnly(10, 0), times);
    }

    // TODO (yours): write a test named Availability_RejectedBookingsReleaseTheirTime.
    //   Copy the Cancelled test above and change the status to AppointmentStatus.Rejected.

    // ----- Booking -----

    [Fact]
    public async Task Book_SavesAPendingAppointment_WithTheEndTimeWorkedOutFromTheService()
    {
        var monday = TestDatabase.NextWeekday(DayOfWeek.Monday);

        var result = await _service.BookAsync(_db.UserId, _db.FacialId, monday, new TimeOnly(10, 0), "  first visit  ");

        Assert.True(result.Succeeded);

        var saved = await _db.Context.Appointments.SingleAsync();
        Assert.Equal(AppointmentStatus.Pending, saved.Status);
        Assert.Equal(new TimeOnly(11, 0), saved.EndTime);
        Assert.Equal("first visit", saved.CustomerNotes);
        Assert.Equal(_db.UserId, saved.UserId);
    }

    [Fact]
    public async Task Book_PreventsDoubleBooking_OfTheSameSlot()
    {
        var monday = TestDatabase.NextWeekday(DayOfWeek.Monday);

        var first = await _service.BookAsync(_db.UserId, _db.FacialId, monday, new TimeOnly(10, 0), null);
        var second = await _service.BookAsync(_db.OtherUserId, _db.FacialId, monday, new TimeOnly(10, 0), null);

        Assert.True(first.Succeeded);
        Assert.False(second.Succeeded);
        Assert.Equal(1, await _db.Context.Appointments.CountAsync());
    }

    [Fact]
    public async Task Book_PreventsOverlappingBookings()
    {
        var monday = TestDatabase.NextWeekday(DayOfWeek.Monday);

        await _service.BookAsync(_db.UserId, _db.FacialId, monday, new TimeOnly(10, 0), null);
        var overlapping = await _service.BookAsync(_db.OtherUserId, _db.FacialId, monday, new TimeOnly(10, 30), null);

        Assert.False(overlapping.Succeeded);
    }

    [Fact]
    public async Task Book_RefusesTimesOutsideBusinessHours()
    {
        var monday = TestDatabase.NextWeekday(DayOfWeek.Monday);

        var tooEarly = await _service.BookAsync(_db.UserId, _db.FacialId, monday, new TimeOnly(8, 0), null);
        var tooLate = await _service.BookAsync(_db.UserId, _db.FacialId, monday, new TimeOnly(16, 30), null);

        Assert.False(tooEarly.Succeeded);
        Assert.False(tooLate.Succeeded);
    }

    [Fact]
    public async Task Book_RefusesDatesInThePast()
    {
        var yesterday = DateOnly.FromDateTime(DateTime.Today).AddDays(-1);

        var result = await _service.BookAsync(_db.UserId, _db.FacialId, yesterday, new TimeOnly(10, 0), null);

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task Book_RefusesInactiveServices()
    {
        var monday = TestDatabase.NextWeekday(DayOfWeek.Monday);

        var facial = await _db.Context.Services.SingleAsync(s => s.ServiceId == _db.FacialId);
        facial.IsActive = false;
        await _db.Context.SaveChangesAsync();

        var result = await _service.BookAsync(_db.UserId, _db.FacialId, monday, new TimeOnly(10, 0), null);

        Assert.False(result.Succeeded);
    }

    // ----- Cancelling -----

    [Fact]
    public async Task Cancel_ReleasesTheTimeSlot()
    {
        var monday = TestDatabase.NextWeekday(DayOfWeek.Monday);
        await _service.BookAsync(_db.UserId, _db.FacialId, monday, new TimeOnly(10, 0), null);
        var booking = await _db.Context.Appointments.SingleAsync();

        var result = await _service.CancelAsync(_db.UserId, booking.AppointmentId);

        Assert.True(result.Succeeded);

        var times = await _service.GetAvailableStartTimesAsync(_db.FacialId, monday);
        Assert.Contains(new TimeOnly(10, 0), times);
    }

    [Fact]
    public async Task Cancel_RefusesToCancelAnotherCustomersBooking()
    {
        var monday = TestDatabase.NextWeekday(DayOfWeek.Monday);
        await _service.BookAsync(_db.UserId, _db.FacialId, monday, new TimeOnly(10, 0), null);
        var booking = await _db.Context.Appointments.SingleAsync();

        var result = await _service.CancelAsync(_db.OtherUserId, booking.AppointmentId);

        Assert.False(result.Succeeded);

        var unchanged = await _db.Context.Appointments.AsNoTracking().SingleAsync();
        Assert.Equal(AppointmentStatus.Pending, unchanged.Status);
    }
}