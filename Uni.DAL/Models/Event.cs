namespace Uni.DAL.Models;
public enum eventVerb { Created, Updated, Deleted, Accepted }
public enum eventRefType { Post, Comment, Project, Collaboration, Review, Message }
public class Event
    {
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid RefId { get; set; }

    public eventVerb Verb { get; set; }
    public eventRefType RefType { get; set; }
    public DateTime CreatedAt { get; set; }

    public ApplicationUser User { get; set; }
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();


    }
