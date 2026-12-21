using GlowBook.Data;
using GlowBook.Models;
using GlowBook.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace GlowBook.Services;

public interface IServiceManagementService
{
    Task<List<Service>> GetAllAsync();

    Task<Service?> GetAsync(int id);

    Task<ServiceFormViewModel?> GetFormAsync(int id);

    Task<bool> NameExistsAsync(string name, int excludeServiceId);

    Task CreateAsync(ServiceFormViewModel model);

    Task<bool> UpdateAsync(ServiceFormViewModel model);

    Task<BookingResult> DeleteAsync(int id);
}

public class ServiceManagementService : IServiceManagementService
{
    private readonly ApplicationDbContext _context;

    public ServiceManagementService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Service>> GetAllAsync()
    {
        return await _context.Services
            .OrderBy(s => s.Name)
            .ToListAsync();
    }

    public async Task<Service?> GetAsync(int id)
    {
        return await _context.Services.FirstOrDefaultAsync(s => s.ServiceId == id);
    }

    public async Task<ServiceFormViewModel?> GetFormAsync(int id)
    {
        var service = await _context.Services.FirstOrDefaultAsync(s => s.ServiceId == id);
        if (service == null)
        {
            return null;
        }

        return new ServiceFormViewModel
        {
            ServiceId = service.ServiceId,
            Name = service.Name,
            Description = service.Description,
            Price = service.Price,
            DurationMinutes = service.DurationMinutes,
            ImageUrl = service.ImageUrl,
            IsActive = service.IsActive
        };
    }

    public async Task<bool> NameExistsAsync(string name, int excludeServiceId)
    {
        // TODO (yours): return true if another service already has this name.
        //   - ignore upper/lower case ("facial" and "Facial" count as the same)
        //   - ignore the service being edited (excludeServiceId; it is 0 for a new service)
        //   hint: _context.Services.AnyAsync(s => s.ServiceId != excludeServiceId && ...)
        //   and s.Name.ToLower() == name.Trim().ToLower() works in the query
        return false;
    }

    public async Task CreateAsync(ServiceFormViewModel model)
    {
        var service = new Service
        {
            Name = model.Name.Trim(),
            Description = model.Description.Trim(),
            Price = model.Price,
            DurationMinutes = model.DurationMinutes,
            ImageUrl = string.IsNullOrWhiteSpace(model.ImageUrl) ? null : model.ImageUrl.Trim(),
            IsActive = model.IsActive
        };

        _context.Services.Add(service);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(ServiceFormViewModel model)
    {
        var service = await _context.Services.FirstOrDefaultAsync(s => s.ServiceId == model.ServiceId);
        if (service == null)
        {
            return false;
        }

        service.Name = model.Name.Trim();
        service.Description = model.Description.Trim();
        service.Price = model.Price;
        service.DurationMinutes = model.DurationMinutes;
        service.ImageUrl = string.IsNullOrWhiteSpace(model.ImageUrl) ? null : model.ImageUrl.Trim();
        service.IsActive = model.IsActive;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<BookingResult> DeleteAsync(int id)
    {
        var service = await _context.Services.FirstOrDefaultAsync(s => s.ServiceId == id);
        if (service == null)
        {
            return new BookingResult(false, "That service could not be found.");
        }

        // Check whether ANY appointment uses this service,
        // whatever its status, because booking history must stay intact.
        bool hasAppointments = await _context.Appointments.AnyAsync(a => a.ServiceId == id);

        if (hasAppointments)
        {
            return new BookingResult(false,
                $"\"{service.Name}\" has bookings and cannot be deleted. Untick Active on the Edit page to hide it from customers instead.");
        }

        _context.Services.Remove(service);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("FOREIGN KEY constraint failed") == true)
        {
            // A foreign key constraint was violated, likely due to a race condition where
            // an appointment was added after our check but before the save completed.
            return new BookingResult(false,
                $"\"{service.Name}\" has bookings and cannot be deleted. Untick Active on the Edit page to hide it from customers instead.");
        }

        return new BookingResult(true);
    }
}
