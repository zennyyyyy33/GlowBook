using GlowBook.Models;
using Microsoft.EntityFrameworkCore;

namespace GlowBook.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        // Apply any pending migrations so the database is always up to date
        await context.Database.MigrateAsync();

        // Only add services if the table is empty, so we never create duplicates
        if (!await context.Services.AnyAsync())
        {
            context.Services.AddRange(
                new Service
                {
                    Name = "Signature Facial",
                    Description = "A deep-cleansing facial with exfoliation, massage and a hydrating mask.",
                    Price = 650m,
                    DurationMinutes = 60
                },
                new Service
                {
                    Name = "Swedish Massage",
                    Description = "A relaxing full-body massage to ease muscle tension and stress.",
                    Price = 750m,
                    DurationMinutes = 60
                },
                new Service
                {
                    Name = "Gel Manicure",
                    Description = "Nail shaping, cuticle care and a long-lasting gel polish finish.",
                    Price = 320m,
                    DurationMinutes = 45
                }
            );

            await context.SaveChangesAsync();
        }

        // Only add business hours if the table is empty
        if (!await context.BusinessHours.AnyAsync())
        {
            var hours = new List<BusinessHours>();

            foreach (var day in Enum.GetValues<DayOfWeek>())
            {
                if (day == DayOfWeek.Sunday)
                {
                    // Closed day: the times are ignored because IsClosed is true
                    hours.Add(new BusinessHours
                    {
                        DayOfWeek = day,
                        IsClosed = true,
                        OpeningTime = new TimeOnly(0, 0),
                        ClosingTime = new TimeOnly(0, 0)
                    });
                }
                else
                {
                    // Open day: 09:00 to 17:00
                    hours.Add(new BusinessHours
                    {
                        DayOfWeek = day,
                        IsClosed = false,
                        OpeningTime = new TimeOnly(9, 0),
                        ClosingTime = new TimeOnly(17, 0)
                    });
                }
            }

            context.BusinessHours.AddRange(hours);
            await context.SaveChangesAsync();
        }
    }
}