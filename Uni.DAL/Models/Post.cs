namespace Uni.DAL.Models;
public class Post
    {
    public Guid Id { get; set; }
    public Guid UserId { get; set; }

    public string Content { get; set; }
    public string MediaUrl { get; set; }
    public string? File { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<string> Tags { get; set; } = new List<string>();

    public ApplicationUser User { get; set; }
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<Like> Likes { get; set; } = new List<Like>();
    }

