using System.ComponentModel.DataAnnotations;

namespace SecondAPI.Model;

public class Post
{
    public int Id { get; set; }

    [Required] public string Title { get; set; } = null!;
    
    [Required] public string Body { get; set; } = null!;
    [Required] public string Status { get; set; } = null!;
    
    public DateTime Created { get; set; } = DateTime.Now;
    public DateTime Updated { get; set; } = DateTime.Now;
}