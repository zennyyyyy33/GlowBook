using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace GlowBook.Tests;

// Starts the real application, using a temporary database file instead of your real one
public class GlowBookFactory : WebApplicationFactory<Program>
{
    private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"glowbook-test-{Guid.NewGuid():N}.db");

    public GlowBookFactory()
    {
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", $"Data Source={_dbPath}");
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        try
        {
            File.Delete(_dbPath);
        }
        catch (IOException)
        {
            // The temp file may still be locked. It's harmless to leave it behind.
        }
    }
}

public class AccessControlTests : IClassFixture<GlowBookFactory>
{
    private readonly HttpClient _client;

    public AccessControlTests(GlowBookFactory factory)
    {
        // Don't follow redirects, so we can see where the app sends the visitor
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }

    [Theory]
    [InlineData("/Admin")]
    [InlineData("/Admin/Appointments")]
    [InlineData("/Admin/Services")]
    [InlineData("/Admin/Hours")]
    [InlineData("/Admin/Customers")]
    [InlineData("/Admin/Reports")]
    [InlineData("/Customer")]
    [InlineData("/Appointments/Book")]
    [InlineData("/Profile")]
    public async Task ProtectedPages_SendAnonymousVisitorsToTheLoginPage(string url)
    {
        var response = await _client.GetAsync(url);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);

        var location = response.Headers.Location?.ToString();
        Assert.NotNull(location);
        Assert.Contains("/Account/Login", location!);
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/Services")]
    [InlineData("/Home/About")]
    [InlineData("/Home/Contact")]
    [InlineData("/Account/Login")]
    [InlineData("/Account/Register")]
    public async Task PublicPages_LoadForAnonymousVisitors(string url)
    {
        var response = await _client.GetAsync(url);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}