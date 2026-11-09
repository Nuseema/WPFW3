namespace WPFW3.DTOs;

public class CreateBlogPostDto
{
    public string Titel { get; set; } = "";

    public string Inhoud { get; set; } = "";

    public DateTime Publicatiedatum { get; set; }
}