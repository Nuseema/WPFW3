
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace WPFW3.Tests;

public class BlogPostsApiTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;

    private const string TestPassword = "TestPassword123!";

    public BlogPostsApiTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private static object ValidBlogPost(string? titel = null)
    {
        return new
        {
            Titel = titel ?? $"Test BlogPost {Guid.NewGuid()}",
            Inhoud = "Dit is een geldige inhoud voor een testblogbericht.",
            Publicatiedatum = DateTime.UtcNow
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

    private async Task<int> CreateBlogPostAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync(
            "/api/blogposts", ValidBlogPost());

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<JsonElement>();

        return result.GetProperty("id").GetInt32();
    }

    [Fact]
    public async Task GetAll_ZonderLogin_GeeftAlleBlogPosts()
    {
        // Arrange

        using var editorClient = await CreateEditorClientAsync();

        var titel1 = $"BlogPost A {Guid.NewGuid()}";
        var titel2 = $"BlogPost B {Guid.NewGuid()}";

        await editorClient.PostAsJsonAsync(
            "/api/blogposts", ValidBlogPost(titel1));

        await editorClient.PostAsJsonAsync(
            "/api/blogposts", ValidBlogPost(titel2));

        using var anonymousClient = _factory.CreateClient();

        // Act

        var response = await anonymousClient.GetAsync("/api/blogposts");

        // Assert

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var blogPosts =
            await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Contains(blogPosts.EnumerateArray(),
            post => post.GetProperty("titel").GetString() == titel1);

        Assert.Contains(blogPosts.EnumerateArray(),
            post => post.GetProperty("titel").GetString() == titel2);
    }

    [Fact]
    public async Task GetById_BestaandBlogPost_GeeftBlogPost()
    {
        // Arrange

        using var client = await CreateEditorClientAsync();

        var id = await CreateBlogPostAsync(client);

        // Act

        var response = await client.GetAsync($"/api/blogposts/{id}");

        // Assert

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var blogPost =
            await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(id, blogPost.GetProperty("id").GetInt32());

        Assert.False(string.IsNullOrWhiteSpace(
            blogPost.GetProperty("titel").GetString()));

        Assert.False(string.IsNullOrWhiteSpace(
            blogPost.GetProperty("inhoud").GetString()));

        Assert.True(blogPost.TryGetProperty("publicatiedatum", out _));
    }

    [Fact]
    public async Task GetById_OnbekendId_Geeft404()
    {
        // Arrange

        using var client = _factory.CreateClient();

        // Act

        var response = await client.GetAsync("/api/blogposts/999999");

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
            "/api/blogposts", ValidBlogPost());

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
            "/api/blogposts", ValidBlogPost());

        // Assert

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Post_AlsEditor_MaaktBlogPostAan()
    {
        // Arrange

        using var client = await CreateEditorClientAsync();

        var blogPostData = ValidBlogPost();

        // Act

        var response = await client.PostAsJsonAsync(
            "/api/blogposts", blogPostData);

        // Assert

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var blogPost =
            await response.Content.ReadFromJsonAsync<JsonElement>();

        var id = blogPost.GetProperty("id").GetInt32();

        var expectedTitle = blogPostData.GetType()
            .GetProperty("Titel")!
            .GetValue(blogPostData);

        Assert.Equal(
            expectedTitle,
            blogPost.GetProperty("titel").GetString());

        var getResponse = await client.GetAsync($"/api/blogposts/{id}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }

    [Fact]
    public async Task Post_AlsAdmin_MaaktBlogPostAan()
    {
        // Arrange

        using var client = await CreateAdminClientAsync();

        // Act

        var response = await client.PostAsJsonAsync(
            "/api/blogposts", ValidBlogPost());

        // Assert

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var blogPost =
            await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.True(blogPost.GetProperty("id").GetInt32() > 0);
        Assert.True(blogPost.TryGetProperty("titel", out _));
    }

    [Fact]
    public async Task Post_AlsEditorMetLegeTitel_Geeft400()
    {
        // Arrange

        using var client = await CreateEditorClientAsync();

        var invalidBlogPost = new
        {
            Titel = "",
            Inhoud = "Dit is een geldige inhoud voor een testblogbericht.",
            Publicatiedatum = DateTime.UtcNow
        };

        // Act

        var response = await client.PostAsJsonAsync(
            "/api/blogposts", invalidBlogPost);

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

        var id = await CreateBlogPostAsync(editorClient);

        using var anonymousClient = _factory.CreateClient();

        // Act

        var response = await anonymousClient.PutAsJsonAsync(
            $"/api/blogposts/{id}", ValidBlogPost("Nieuwe titel"));

        // Assert

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

        var getResponse = await editorClient.GetAsync($"/api/blogposts/{id}");

        var blogPost =
            await getResponse.Content.ReadFromJsonAsync<JsonElement>();

        Assert.NotEqual(
            "Nieuwe titel",
            blogPost.GetProperty("titel").GetString());
    }

    [Fact]
    public async Task Put_AlsGast_Geeft403()
    {
        // Arrange

        using var editorClient = await CreateEditorClientAsync();

        var id = await CreateBlogPostAsync(editorClient);

        using var guestClient = await CreateGuestClientAsync();

        // Act

        var response = await guestClient.PutAsJsonAsync(
            $"/api/blogposts/{id}", ValidBlogPost("Nieuwe titel"));

        // Assert

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);

        var getResponse = await editorClient.GetAsync($"/api/blogposts/{id}");

        var blogPost =
            await getResponse.Content.ReadFromJsonAsync<JsonElement>();

        Assert.NotEqual(
            "Nieuwe titel",
            blogPost.GetProperty("titel").GetString());
    }

    [Fact]
    public async Task Put_AlsEditor_WijzigtBlogPost()
    {
        // Arrange

        using var client = await CreateEditorClientAsync();

        var id = await CreateBlogPostAsync(client);

        var updatedBlogPost = ValidBlogPost("Gewijzigd blogbericht");

        // Act

        var response = await client.PutAsJsonAsync(
            $"/api/blogposts/{id}", updatedBlogPost);

        // Assert

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var getResponse = await client.GetAsync($"/api/blogposts/{id}");

        var blogPost =
            await getResponse.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(
            "Gewijzigd blogbericht",
            blogPost.GetProperty("titel").GetString());
    }

    [Fact]
    public async Task Put_AlsAdmin_WijzigtBlogPost()
    {
        // Arrange

        using var client = await CreateAdminClientAsync();

        var id = await CreateBlogPostAsync(client);

        var updatedBlogPost = ValidBlogPost("Admin wijziging");

        // Act

        var response = await client.PutAsJsonAsync(
            $"/api/blogposts/{id}", updatedBlogPost);

        // Assert

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var getResponse = await client.GetAsync($"/api/blogposts/{id}");

        var blogPost =
            await getResponse.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(
            "Admin wijziging",
            blogPost.GetProperty("titel").GetString());
    }

    [Fact]
    public async Task Put_AlsEditorMetOngeldigeData_Geeft400()
    {
        // Arrange

        using var client = await CreateEditorClientAsync();

        var id = await CreateBlogPostAsync(client);

        var invalidBlogPost = new
        {
            Titel = "",
            Inhoud = "Dit is een geldige inhoud voor een testblogbericht.",
            Publicatiedatum = DateTime.UtcNow
        };

        // Act

        var response = await client.PutAsJsonAsync(
            $"/api/blogposts/{id}", invalidBlogPost);

        // Assert

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var getResponse = await client.GetAsync($"/api/blogposts/{id}");

        var blogPost =
            await getResponse.Content.ReadFromJsonAsync<JsonElement>();

        Assert.NotEqual("", blogPost.GetProperty("titel").GetString());
    }

    [Fact]
    public async Task Put_AlsEditorMetOnbekendId_Geeft404()
    {
        // Arrange

        using var client = await CreateEditorClientAsync();

        // Act

        var response = await client.PutAsJsonAsync(
            "/api/blogposts/999999", ValidBlogPost());

        // Assert

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_ZonderLogin_Geeft401()
    {
        // Arrange

        using var editorClient = await CreateEditorClientAsync();

        var id = await CreateBlogPostAsync(editorClient);

        using var anonymousClient = _factory.CreateClient();

        // Act

        var response = await anonymousClient.DeleteAsync(
            $"/api/blogposts/{id}");

        // Assert

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

        var getResponse = await editorClient.GetAsync($"/api/blogposts/{id}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_AlsGast_Geeft403()
    {
        // Arrange

        using var editorClient = await CreateEditorClientAsync();

        var id = await CreateBlogPostAsync(editorClient);

        using var guestClient = await CreateGuestClientAsync();

        // Act

        var response = await guestClient.DeleteAsync(
            $"/api/blogposts/{id}");

        // Assert

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);

        var getResponse = await editorClient.GetAsync($"/api/blogposts/{id}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_AlsEditor_VerwijdertBlogPost()
    {
        // Arrange

        using var client = await CreateEditorClientAsync();

        var id = await CreateBlogPostAsync(client);

        // Act

        var response = await client.DeleteAsync($"/api/blogposts/{id}");

        // Assert

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var getResponse = await client.GetAsync($"/api/blogposts/{id}");

        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_AlsAdmin_VerwijdertBlogPost()
    {
        // Arrange

        using var client = await CreateAdminClientAsync();

        var id = await CreateBlogPostAsync(client);

        // Act

        var response = await client.DeleteAsync($"/api/blogposts/{id}");

        // Assert

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var getResponse = await client.GetAsync($"/api/blogposts/{id}");

        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_AlsEditorMetOnbekendId_Geeft404()
    {
        // Arrange

        using var client = await CreateEditorClientAsync();

        // Act

        var response = await client.DeleteAsync("/api/blogposts/999999");

        // Assert

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
