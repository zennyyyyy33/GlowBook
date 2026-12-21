using GlowBook.Data;
using GlowBook.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace GlowBook.Tests;

// A fresh, empty SQLite database held in memory, created for each test class instance
public sealed class TestDatabase : IDisposable
{
    private readonly SqliteConnection _connection;

    public ApplicationDbContext Context { get; }

    public string UserId { get; } = "customer-1";
    public string OtherUserId { get; } = "customer-2";

    public int FacialId { get; private set; }    // 60 minutes
    public int ManicureId { get; private set; } // 45 minutes

    public TestDatabase()
    {
        // The database lives as long as this connection stays open
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;

        Context = new ApplicationDbContext(options);
        Context.Database.EnsureCreated();

        Seed();
    }

    private void Seed()
    {
        Context.Users.AddRange(
            new ApplicationUser { Id = UserId, UserName = "one@test.com", Email = "one@test.com", FullName = "Customer One" },
            new ApplicationUser { Id = OtherUserId, UserName = "two@test.com", Email = "two@test.com", FullName = "Customer Two" });

        var facial = new Service { Name = "Facial", Description = "Test facial", Price = 650m, DurationMinutes = 60 };
        var manicure = new Service { Name = "Manicure", Description = "Test manicure", Price = 320m, DurationMinutes = 45 };
        Context.Services.AddRange(facial, manicure);

        foreach (var day in Enum.GetValues<DayOfWeek>())
        {
            var closed = day == DayOfWeek.Sunday;

            Context.BusinessHours.Add(new BusinessHours
            {
                DayOfWeek = day,
                IsClosed = closed,
                OpeningTime = closed ? new TimeOnly(0, 0) : new TimeOnly(9, 0),
                ClosingTime = closed ? new TimeOnly(0, 0) : new TimeOnly(17, 0)
            });
        }

        Context.SaveChanges();

        FacialId = facial.ServiceId;
        ManicureId = manicure.ServiceId;
    }

    // The next given weekday at least a week away, so tests never depend on "today"
    public static DateOnly NextWeekday(DayOfWeek day)
    {
        var date = DateOnly.FromDateTime(DateTime.Today).AddDays(7);

        while (date.DayOfWeek != day)
        {
            date = date.AddDays(1);
        }

        return date;
    }

    public void Dispose()
    {
        Context.Dispose();
        _connection.Dispose();
    }
}