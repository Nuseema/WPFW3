namespace WPFW3.DTOs;

public class BlogPostDto
{
    public int Id { get; set; }

    public string Titel { get; set; } = "";

    public string Inhoud { get; set; } = "";

    public DateTime Publicatiedatum { get; set; }
}