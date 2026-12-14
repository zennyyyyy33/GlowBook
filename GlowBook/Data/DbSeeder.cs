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

        // TODO (your exercise): seed the BusinessHours table
    }
}
