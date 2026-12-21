# GlowBook

A web-based appointment booking and management system for a beauty and wellness business, built with ASP.NET Core MVC, Entity Framework Core and SQLite.

Customers browse services, pick an available time and manage their own bookings. Administrators confirm or reject bookings, manage services and opening hours, and see reports. The project was built to practise MVC architecture, database design, authentication and authorisation, business-rule validation and automated testing.

## Problem statement

Small salons often take bookings by phone and message, which leads to double bookings, missed requests and no record of what has happened. GlowBook replaces that with one system where available times are calculated from the business's opening hours and existing bookings, so a customer can only ever book a time that is really free.

## Features

**Customers**
- Register, log in and log out
- Browse active services with price and duration
- Book an appointment: choose a service and date, then pick from live available times
- Dashboard with upcoming appointments and booking history
- Cancel upcoming appointments
- Update profile details

**Administrators**
- Dashboard with live statistics and recent bookings
- Confirm, reject, complete or cancel bookings (only valid status changes are allowed)
- Search and filter appointments by customer, status, service and date
- Create, edit and delete services (a service with bookings can't be deleted; deactivate it instead)
- Edit opening hours for each day of the week
- Customer list with booking history
- Reports: bookings by status, by service, by weekday, and revenue from completed bookings

**Public pages:** Home, Services, About, Contact (opening hours are read live from the database).

## Booking rules (enforced on the server)

- Appointments can't be booked in the past
- Appointments must fit inside the business's opening hours
- The length of an appointment comes from the selected service
- Overlapping bookings are rejected, and the check and the save happen under a lock to prevent simultaneous double bookings
- Cancelled and rejected bookings release their time slot
- Customers can only see and cancel their own bookings

JavaScript only improves the experience (loading available times). Every rule is checked again on the server.

## Technologies

- C# and ASP.NET Core MVC (.NET 10)
- Entity Framework Core with SQLite and migrations
- ASP.NET Core Identity (password hashing, roles)
- LINQ
- HTML5, CSS3, JavaScript and Bootstrap 5
- xUnit for unit and integration tests
- Git and GitHub

## Architecture

The application follows the MVC pattern. Controllers stay thin and ask service classes to do the work, which keeps business rules out of controllers and makes them easy to test.

```
GlowBook/
  Controllers/    Handle requests and choose a view or redirect
  Models/         Database entities (Service, Appointment, BusinessHours, ApplicationUser)
  ViewModels/     Data shaped for specific pages and forms
  Services/       Business logic (booking, availability, reports, admin actions)
  Data/           DbContext and database seeders
  Views/          Razor views and shared layout
  wwwroot/        CSS, JavaScript and static files
  Migrations/     EF Core migrations
GlowBook.Tests/   xUnit unit and integration tests
```

Role-based authorisation uses `[Authorize(Roles = ...)]` on controllers, so every action in a controller is protected automatically.

## Database

| Table | Purpose |
|---|---|
| AspNetUsers / AspNetRoles / AspNetUserRoles | Accounts and roles (Identity) |
| Services | Name, description, price, duration, active flag |
| Appointments | Customer, service, date, start and end time, status, notes |
| BusinessHours | One row per weekday: opening time, closing time, closed flag |

Appointment status values: `Pending`, `Confirmed`, `Rejected`, `Cancelled`, `Completed`.

A service or customer with bookings can't be deleted (restrict-delete relationships), so booking history is never lost.

## Getting started

**Requirements:** .NET 10 SDK, and Visual Studio 2026 or the .NET CLI.

```bash
git clone https://github.com/zennyyyyy33/GlowBook.git
cd GlowBook/GlowBook
```

### Configuration

No passwords are stored in the repository. The first administrator is created from user secrets:

```bash
dotnet user-secrets set "SeedAdmin:Email" "admin@example.com"
dotnet user-secrets set "SeedAdmin:Password" "choose-a-strong-password-1A"
```

The password needs at least 8 characters, one uppercase letter and one digit.

### Run

```bash
dotnet run
```

On startup the app applies the migrations, creates the SQLite database file, and seeds sample services and opening hours. Open the HTTPS address printed in the console. Register a new account to try the customer side, and log in with the seeded admin account to try the admin side.

## Testing

```bash
dotnet test
```

- **Unit tests** cover availability calculation, overlap and double-booking prevention, booking outside opening hours, past dates, cancelling (including another customer's booking), and the allowed status changes for admins.
- **Integration tests** start the real application and check that protected pages redirect anonymous visitors to the login page.

## Screenshots

| | |
|---|---|
| ![Home](docs/screenshots/home.png) | ![Services](docs/screenshots/services.png) |
| ![Booking](docs/screenshots/booking.png) | ![Customer dashboard](docs/screenshots/customer-dashboard.png) |
| ![Admin dashboard](docs/screenshots/admin-dashboard.png) | ![Manage appointments](docs/screenshots/admin-appointments.png) |
| ![Reports](docs/screenshots/reports.png) | |

## Future improvements

- Store the price on each appointment, so later price changes don't alter old reports
- Database-level protection against double booking, for deployments with several servers
- Email or SMS confirmations and reminders
- Integration tests for logged-in roles (a customer must be refused on admin pages)
- Multiple staff members with their own calendars
- Online payments and deposits
- Pagination on long lists
- Deployment to a cloud host with a production database