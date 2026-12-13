
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace WPFW3.Tests;

public class ProjectsApiTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;

    private const string TestPassword = "TestPassword123!";

    public ProjectsApiTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private static object ValidProject(string? titel = null)
    {
        return new
        {
            Titel = titel ?? $"Test Project {Guid.NewGuid()}",
            Beschrijving = "Dit is een geldige testbeschrijving.",
            Categorie = "Test",
            GitHubUrl = "https://github.com/test/project",
            Datum = DateTime.UtcNow
        };
    }

    private async Task<HttpClient> CreateEditorClientAsync()
    {
        var email = $"editor-{Guid.NewGuid()}@test.com";

        await _factory.CreateUserWithRoleAsync(
            email, TestPassword, "Editor");

        return await _factory.CreateAuthenticatedClientAsync(
            email, TestPassword);
    }

    private async Task<HttpClient> CreateAdminClientAsync()
    {
        var email = $"admin-{Guid.NewGuid()}@test.com";

        await _factory.CreateUserWithRoleAsync(
            email, TestPassword, "Admin");

        return await _factory.CreateAuthenticatedClientAsync(
            email, TestPassword);
    }

    private async Task<HttpClient> CreateGuestClientAsync()
    {
        var email = $"guest-{Guid.NewGuid()}@test.com";

        await _factory.CreateUserWithRoleAsync(
            email, TestPassword, "Gast");

        return await _factory.CreateAuthenticatedClientAsync(
            email, TestPassword);
    }

    private async Task<int> CreateProjectAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync(
            "/api/projects", ValidProject());

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<JsonElement>();

        return result.GetProperty("id").GetInt32();
    }

    [Fact]
    public async Task GetAll_ZonderLogin_GeeftAlleProjecten()
    {
        // Arrange

        using var client = await CreateEditorClientAsync();

        var titel1 = $"Project A {Guid.NewGuid()}";
        var titel2 = $"Project B {Guid.NewGuid()}";

        await client.PostAsJsonAsync("/api/projects", ValidProject(titel1));
        await client.PostAsJsonAsync("/api/projects", ValidProject(titel2));

        using var anonymousClient = _factory.CreateClient();

        // Act

        var response = await anonymousClient.GetAsync("/api/projects");

        // Assert

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var projects = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Contains(projects.EnumerateArray(),
            project => project.GetProperty("titel").GetString() == titel1);

        Assert.Contains(projects.EnumerateArray(),
            project => project.GetProperty("titel").GetString() == titel2);
    }

    [Fact]
    public async Task GetById_BestaandProject_GeeftProject()
    {
        // Arrange

        using var client = await CreateEditorClientAsync();

        var id = await CreateProjectAsync(client);

        // Act

        var response = await client.GetAsync($"/api/projects/{id}");

        // Assert

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var project = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(id, project.GetProperty("id").GetInt32());
        Assert.False(string.IsNullOrWhiteSpace(
            project.GetProperty("titel").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(
            project.GetProperty("beschrijving").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(
            project.GetProperty("categorie").GetString()));
        Assert.True(project.TryGetProperty("datum", out _));
    }

    [Fact]
    public async Task GetById_OnbekendId_Geeft404()
    {
        // Arrange

        using var client = _factory.CreateClient();

        // Act

        var response = await client.GetAsync("/api/projects/999999");

        // Assert

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Post_ZonderLogin_Geeft401()
    {
        // Arrange

        using var client = _factory.CreateClient();

        // Act

        var response = await client.PostAsJsonAsync(
            "/api/projects", ValidProject());

        // Assert

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Post_AlsGast_Geeft403()
    {
        // Arrange

        using var client = await CreateGuestClientAsync();

        // Act

        var response = await client.PostAsJsonAsync(
            "/api/projects", ValidProject());

        // Assert

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Post_AlsEditor_MaaktProjectAan()
    {
        // Arrange

        using var client = await CreateEditorClientAsync();

        var projectData = ValidProject();

        // Act

        var response = await client.PostAsJsonAsync(
            "/api/projects", projectData);

        // Assert

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var project = await response.Content.ReadFromJsonAsync<JsonElement>();

        var id = project.GetProperty("id").GetInt32();

        Assert.Equal(
            projectData.GetType().GetProperty("Titel")!.GetValue(projectData),
            project.GetProperty("titel").GetString());

        var getResponse = await client.GetAsync($"/api/projects/{id}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }

    [Fact]
    public async Task Post_AlsAdmin_MaaktProjectAan()
    {
        // Arrange

        using var client = await CreateAdminClientAsync();

        // Act

        var response = await client.PostAsJsonAsync(
            "/api/projects", ValidProject());

        // Assert

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var project = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.True(project.GetProperty("id").GetInt32() > 0);
        Assert.True(project.TryGetProperty("titel", out _));
    }

    [Fact]
    public async Task Post_AlsEditorMetLegeTitel_Geeft400()
    {
        // Arrange

        using var client = await CreateEditorClientAsync();

        var project = new
        {
            Titel = "",
            Beschrijving = "Dit is een geldige testbeschrijving.",
            Categorie = "Test",
            GitHubUrl = "https://github.com/test/project",
            Datum = DateTime.UtcNow
        };

        // Act

        var response = await client.PostAsJsonAsync(
            "/api/projects", project);

        // Assert

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();

        Assert.Contains("Titel", content, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Put_ZonderLogin_Geeft401()
    {
        // Arrange

        using var editorClient = await CreateEditorClientAsync();

        var id = await CreateProjectAsync(editorClient);

        using var anonymousClient = _factory.CreateClient();

        // Act

        var response = await anonymousClient.PutAsJsonAsync(
            $"/api/projects/{id}", ValidProject("Nieuwe titel"));

        // Assert

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

        var getResponse = await editorClient.GetAsync($"/api/projects/{id}");

        var project = await getResponse.Content.ReadFromJsonAsync<JsonElement>();

        Assert.NotEqual(
            "Nieuwe titel",
            project.GetProperty("titel").GetString());
    }

    [Fact]
    public async Task Put_AlsGast_Geeft403()
    {
        // Arrange

        using var editorClient = await CreateEditorClientAsync();

        var id = await CreateProjectAsync(editorClient);

        using var guestClient = await CreateGuestClientAsync();

        // Act

        var response = await guestClient.PutAsJsonAsync(
            $"/api/projects/{id}", ValidProject("Nieuwe titel"));

        // Assert

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);

        var getResponse = await editorClient.GetAsync($"/api/projects/{id}");

        var project = await getResponse.Content.ReadFromJsonAsync<JsonElement>();

        Assert.NotEqual(
            "Nieuwe titel",
            project.GetProperty("titel").GetString());
    }

    [Fact]
    public async Task Put_AlsEditor_WijzigtProject()
    {
        // Arrange

        using var client = await CreateEditorClientAsync();

        var id = await CreateProjectAsync(client);

        var updatedProject = ValidProject("Gewijzigd project");

        // Act

        var response = await client.PutAsJsonAsync(
            $"/api/projects/{id}", updatedProject);

        // Assert

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var getResponse = await client.GetAsync($"/api/projects/{id}");

        var project = await getResponse.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(
            "Gewijzigd project",
            project.GetProperty("titel").GetString());
    }

    [Fact]
    public async Task Put_AlsAdmin_WijzigtProject()
    {
        // Arrange

        using var client = await CreateAdminClientAsync();

        var id = await CreateProjectAsync(client);

        var updatedProject = ValidProject("Admin wijziging");

        // Act

        var response = await client.PutAsJsonAsync(
            $"/api/projects/{id}", updatedProject);

        // Assert

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var getResponse = await client.GetAsync($"/api/projects/{id}");

        var project = await getResponse.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(
            "Admin wijziging",
            project.GetProperty("titel").GetString());
    }

    [Fact]
    public async Task Put_AlsEditorMetOngeldigeData_Geeft400()
    {
        // Arrange

        using var client = await CreateEditorClientAsync();

        var id = await CreateProjectAsync(client);

        var invalidProject = new
        {
            Titel = "",
            Beschrijving = "Dit is een geldige testbeschrijving.",
            Categorie = "Test",
            GitHubUrl = "https://github.com/test/project",
            Datum = DateTime.UtcNow
        };

        // Act

        var response = await client.PutAsJsonAsync(
            $"/api/projects/{id}", invalidProject);

        // Assert

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var getResponse = await client.GetAsync($"/api/projects/{id}");

        var project = await getResponse.Content.ReadFromJsonAsync<JsonElement>();

        Assert.NotEqual("", project.GetProperty("titel").GetString());
    }

    [Fact]
    public async Task Put_AlsEditorMetOnbekendId_Geeft404()
    {
        // Arrange

        using var client = await CreateEditorClientAsync();

        // Act

        var response = await client.PutAsJsonAsync(
            "/api/projects/999999", ValidProject());

        // Assert

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_ZonderLogin_Geeft401()
    {
        // Arrange

        using var editorClient = await CreateEditorClientAsync();

        var id = await CreateProjectAsync(editorClient);

        using var anonymousClient = _factory.CreateClient();

        // Act

        var response = await anonymousClient.DeleteAsync(
            $"/api/projects/{id}");

        // Assert

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

        var getResponse = await editorClient.GetAsync($"/api/projects/{id}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_AlsGast_Geeft403()
    {
        // Arrange

        using var editorClient = await CreateEditorClientAsync();

        var id = await CreateProjectAsync(editorClient);

        using var guestClient = await CreateGuestClientAsync();

        // Act

        var response = await guestClient.DeleteAsync(
            $"/api/projects/{id}");

        // Assert

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);

        var getResponse = await editorClient.GetAsync($"/api/projects/{id}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_AlsEditor_VerwijdertProject()
    {
        // Arrange

        using var client = await CreateEditorClientAsync();

        var id = await CreateProjectAsync(client);

        // Act

        var response = await client.DeleteAsync($"/api/projects/{id}");

        // Assert

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var getResponse = await client.GetAsync($"/api/projects/{id}");

        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_AlsAdmin_VerwijdertProject()
    {
        // Arrange

        using var client = await CreateAdminClientAsync();

        var id = await CreateProjectAsync(client);

        // Act

        var response = await client.DeleteAsync($"/api/projects/{id}");

        // Assert

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var getResponse = await client.GetAsync($"/api/projects/{id}");

        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_AlsEditorMetOnbekendId_Geeft404()
    {
        // Arrange

        using var client = await CreateEditorClientAsync();

        // Act

        var response = await client.DeleteAsync("/api/projects/999999");

        // Assert

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
