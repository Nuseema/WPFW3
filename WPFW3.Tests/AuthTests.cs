
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using WPFW3.Data;
using Xunit;

namespace WPFW3.Tests;

public class AuthTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;

    public AuthTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private static object ValidRegistration(string? email = null)
    {
        return new
        {
            Email = email ?? $"user-{Guid.NewGuid()}@test.com",
            Password = "StrongPassword123!"
        };
    }

    [Fact]
    public async Task Register_GeldigeGegevens_Geeft201EnGastRol()
    {
        // Arrange
        using var client = _factory.CreateClient();
        var registration = ValidRegistration();

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/auth/register", registration);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        using var scope = _factory.Services.CreateScope();
        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<IdentityUser>>();

        var email = registration.GetType()
            .GetProperty("Email")!.GetValue(registration)!.ToString()!;

        var user = await userManager.FindByEmailAsync(email);

        Assert.NotNull(user);
        Assert.True(await userManager.IsInRoleAsync(user, "Gast"));
    }

    [Fact]
    public async Task Register_DubbelEmail_Geeft400()
    {
        // Arrange
        using var client = _factory.CreateClient();
        var registration = ValidRegistration();

        await client.PostAsJsonAsync("/api/auth/register", registration);

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/auth/register", registration);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Register_ZwakWachtwoord_Geeft400()
    {
        // Arrange
        using var client = _factory.CreateClient();

        var registration = new
        {
            Email = $"weak-{Guid.NewGuid()}@test.com",
            Password = "123"
        };

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/auth/register", registration);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Register_MetExtraRoleAdmin_BlijftGast()
    {
        // Arrange
        using var client = _factory.CreateClient();

        var registration = new
        {
            Email = $"role-{Guid.NewGuid()}@test.com",
            Password = "StrongPassword123!",
            Role = "Admin"
        };

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/auth/register", registration);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        using var scope = _factory.Services.CreateScope();
        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<IdentityUser>>();

        var user = await userManager.FindByEmailAsync(registration.Email);

        Assert.NotNull(user);
        Assert.True(await userManager.IsInRoleAsync(user, "Gast"));
        Assert.False(await userManager.IsInRoleAsync(user, "Admin"));
    }

    [Fact]
    public async Task Login_GeldigeGegevens_Geeft200EnCookie()
    {
        // Arrange
        var email = $"login-{Guid.NewGuid()}@test.com";
        const string password = "StrongPassword123!";

        await _factory.CreateUserWithRoleAsync(email, password, "Gast");

        using var client = _factory.CreateClient();

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/auth/login",
            new { Email = email, Password = password });

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        Assert.True(response.Headers.TryGetValues(
            "Set-Cookie", out var cookies));

        Assert.Contains(cookies!, cookie =>
            cookie.Contains(".AspNetCore.Identity.Application"));
    }

    [Fact]
    public async Task Login_VerkeerdWachtwoord_Geeft401ZonderCookie()
    {
        // Arrange
        var email = $"wrong-{Guid.NewGuid()}@test.com";
        const string password = "StrongPassword123!";

        await _factory.CreateUserWithRoleAsync(email, password, "Gast");

        using var client = _factory.CreateClient();

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/auth/login",
            new { Email = email, Password = "WrongPassword123!" });

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

        Assert.False(response.Headers.Contains("Set-Cookie"));
    }

    [Fact]
    public async Task Login_OnbekendEmail_Geeft401()
    {
        // Arrange
        using var client = _factory.CreateClient();

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/auth/login",
            new
            {
                Email = $"unknown-{Guid.NewGuid()}@test.com",
                Password = "StrongPassword123!"
            });

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

        Assert.False(response.Headers.Contains("Set-Cookie"));
    }
}
