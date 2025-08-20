namespace Uni.DAL.Models;
public enum CollabStatus { Pending, Accepted, Rejected, Cancelled }
public class CollaborationRequest
    {
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public Guid ProviderId { get; set; }

    public string ServiceTitle { get; set; }
    public string Description { get; set; }
    public int PointsOffered { get; set; }
    public DateTime Deadline { get; set; }
    public CollabStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }

    public ApplicationUser Client { get; set; }
    public ApplicationUser Provider { get; set; }
    public Project Project { get; set; }
    public Review Review { get; set; }
    public ICollection<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
    }
