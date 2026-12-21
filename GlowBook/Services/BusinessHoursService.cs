using GlowBook.Data;
using GlowBook.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace GlowBook.Services;

public interface IBusinessHoursService
{
    Task<BusinessHoursViewModel> GetAsync();

    Task<BookingResult> UpdateAsync(BusinessHoursViewModel model);
}

public class BusinessHoursService : IBusinessHoursService
{
    private readonly ApplicationDbContext _context;

    public BusinessHoursService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<BusinessHoursViewModel> GetAsync()
    {
        var rows = await _context.BusinessHours.ToListAsync();

        // Show Monday first and Sunday last. DayOfWeek has Sunday = 0, so shift it.
        var days = rows
            .OrderBy(b => ((int)b.DayOfWeek + 6) % 7)
            .Select(b => new DayHoursViewModel
            {
                BusinessHoursId = b.BusinessHoursId,
                DayOfWeek = b.DayOfWeek,
                IsClosed = b.IsClosed,
                OpeningTime = b.OpeningTime,
                ClosingTime = b.ClosingTime
            })
            .ToList();

        return new BusinessHoursViewModel { Days = days };
    }

    public async Task<BookingResult> UpdateAsync(BusinessHoursViewModel model)
    {
        // TODO (yours): validate before saving. For every day that is NOT closed,
        //   the closing time must be later than the opening time.
        //   If one is wrong, return:
        //     new BookingResult(false, $"{day.DayOfWeek}: closing time must be after opening time.")
        //   hint: foreach (var day in model.Days) { if (!day.IsClosed && day.ClosingTime <= day.OpeningTime) ... }

        var rows = await _context.BusinessHours.ToListAsync();

        foreach (var day in model.Days)
        {
            // Match on the ID, and never trust the day name sent by the browser
            var row = rows.FirstOrDefault(r => r.BusinessHoursId == day.BusinessHoursId);
            if (row == null)
            {
                continue;
            }

            row.IsClosed = day.IsClosed;
            row.OpeningTime = day.OpeningTime;
            row.ClosingTime = day.ClosingTime;
        }

        await _context.SaveChangesAsync();
        return new BookingResult(true);
    }
}