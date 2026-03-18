namespace WebAPI.Models;

public class CreateBookRequest
{
    public string Title { get; set; }
    public string Author { get; set; }
    public string Description { get; set; }
}