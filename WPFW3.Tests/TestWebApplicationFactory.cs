
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using WPFW3.Data;

namespace WPFW3.Tests;

public class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection;

    public TestWebApplicationFactory()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        using var scope = Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<PortfolioDbContext>();

        db.Database.EnsureCreated();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        SeedRolesAsync(roleManager).GetAwaiter().GetResult();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            var dbContextOptions = services
                .Where(service =>
                    service.ServiceType ==
                    typeof(DbContextOptions<PortfolioDbContext>))
                .ToList();

            foreach (var descriptor in dbContextOptions)
            {
                services.Remove(descriptor);
            }

            var dbContextConfigurations = services
                .Where(service =>
                    service.ServiceType ==
                    typeof(IDbContextOptionsConfiguration<PortfolioDbContext>))
                .ToList();

            foreach (var descriptor in dbContextConfigurations)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<PortfolioDbContext>(options =>
                options.UseSqlite(_connection));
        });
    }

    // Alle testclients gebruiken automatisch CSRF-beveiliging.
    public new HttpClient CreateClient()
    {
        return CreateDefaultClient(new CsrfTokenHandler());
    }

    private static async Task SeedRolesAsync(
        RoleManager<IdentityRole> roleManager)
    {
        string[] roles = { "Gast", "Editor", "Admin" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(
                    new IdentityRole(role));

                if (!result.Succeeded)
                {
                    throw new Exception(
                        $"Kon rol {role} niet aanmaken: " +
                        string.Join(", ",
                            result.Errors.Select(error => error.Description)));
                }
            }
        }
    }

    public async Task<IdentityUser> CreateUserWithRoleAsync(
        string email,
        string password,
        string role)
    {
        using var scope = Services.CreateScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<IdentityUser>>();

        var user = new IdentityUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true
        };

        var createResult = await userManager.CreateAsync(user, password);

        if (!createResult.Succeeded)
        {
            throw new Exception(
                "Testgebruiker kon niet worden aangemaakt: " +
                string.Join(", ",
                    createResult.Errors.Select(error => error.Description)));
        }

        var roleResult = await userManager.AddToRoleAsync(user, role);

        if (!roleResult.Succeeded)
        {
            throw new Exception(
                $"Rol {role} kon niet worden toegewezen: " +
                string.Join(", ",
                    roleResult.Errors.Select(error => error.Description)));
        }

        return user;
    }

    public async Task<HttpClient> CreateAuthenticatedClientAsync(
        string email,
        string password)
    {
        var client = CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/auth/login",
            new
            {
                Email = email,
                Password = password
            });

        if (!response.IsSuccessStatusCode)
        {
            var responseBody = await response.Content.ReadAsStringAsync();

            client.Dispose();

            throw new Exception(
                $"Inloggen van testgebruiker is mislukt. " +
                $"Statuscode: {(int)response.StatusCode}. " +
                $"Antwoord: {responseBody}");
        }

        return client;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _connection.Dispose();
        }

        base.Dispose(disposing);
    }

    private sealed class CsrfTokenHandler : DelegatingHandler
    {
        private readonly CookieContainer _cookies = new();

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var requestUri = request.RequestUri!;

            AddCookiesToRequest(request, requestUri);

            var method = request.Method;

            var requiresCsrf =
                method != HttpMethod.Get &&
                method != HttpMethod.Head &&
                method != HttpMethod.Options &&
                method != HttpMethod.Trace;

            if (requiresCsrf)
            {
                var csrfUrl = new Uri(requestUri, "/api/auth/csrf");

                using var csrfRequest = new HttpRequestMessage(
                    HttpMethod.Get,
                    csrfUrl);

                AddCookiesToRequest(csrfRequest, csrfUrl);

                using var csrfResponse = await base.SendAsync(
                    csrfRequest,
                    cancellationToken);

                StoreCookies(csrfResponse, csrfUrl);

                if (!csrfResponse.IsSuccessStatusCode)
                {
                    throw new Exception(
                        "Ophalen van het CSRF-token is mislukt. " +
                        $"Statuscode: {(int)csrfResponse.StatusCode}. " +
                        $"Antwoord: {await csrfResponse.Content.ReadAsStringAsync()}");
                }

                var csrfData =
                    await csrfResponse.Content
                        .ReadFromJsonAsync<CsrfTokenResponse>(
                            cancellationToken: cancellationToken);

                if (string.IsNullOrWhiteSpace(csrfData?.Token))
                {
                    throw new Exception(
                        "Er is geen geldig CSRF-token ontvangen.");
                }

                request.Headers.Remove("X-XSRF-TOKEN");
                request.Headers.Add("X-XSRF-TOKEN", csrfData.Token);

                AddCookiesToRequest(request, requestUri);
            }

            var response = await base.SendAsync(
                request,
                cancellationToken);

            StoreCookies(response, requestUri);

            return response;
        }

        private void AddCookiesToRequest(
            HttpRequestMessage request,
            Uri uri)
        {
            var cookieHeader = _cookies.GetCookieHeader(uri);

            if (!string.IsNullOrWhiteSpace(cookieHeader))
            {
                request.Headers.Remove("Cookie");
                request.Headers.TryAddWithoutValidation(
                    "Cookie",
                    cookieHeader);
            }
        }

        private void StoreCookies(
            HttpResponseMessage response,
            Uri uri)
        {
            if (response.Headers.TryGetValues(
                "Set-Cookie",
                out var cookieHeaders))
            {
                foreach (var cookieHeader in cookieHeaders)
                {
                    _cookies.SetCookies(uri, cookieHeader);
                }
            }
        }
    }

    private sealed record CsrfTokenResponse(string Token);
}
