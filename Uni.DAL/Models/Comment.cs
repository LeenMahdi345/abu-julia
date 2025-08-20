
namespace Uni.DAL.Models;
public class Comment
    {
    public Guid Id { get; set; }
    public Guid PostId { get; set; }
    public Guid UserId { get; set; }

    public string Content { get; set; }
    public DateTime CreatedAt { get; set; }

    public Post Post { get; set; }
    public ApplicationUser User { get; set; }
    }

