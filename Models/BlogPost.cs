namespace WPFW3.Models;

public class BlogPost
{
    public int Id { get; set; }

    public string Titel { get; set; } = "";

    public string Inhoud { get; set; } = "";

    public DateTime Publicatiedatum { get; set; }
}