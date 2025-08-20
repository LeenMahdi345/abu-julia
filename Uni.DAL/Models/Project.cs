namespace Uni.DAL.Models;
public enum ProjectStatus { TODO, InProgress, InReview, Completed }
public class Project
    {
    public Guid Id { get; set; }
    public Guid OwnerId { get; set; }
    public Guid SubServiceId { get; set; }
    public Guid? CollaborationRequestId { get; set; }

    public string Title { get; set; }
    public string Description { get; set; }
    public decimal Rating { get; set; }
    public List<string> Tags { get; set; } = new List<string>();
    public DateTime Deadline { get; set; }
    public ProjectStatus Status { get; set; }
    public int Points { get; set; }
    public bool IsCollaboration { get; set; }
    public bool IsPosted { get; set; }
    public string Img { get; set; }


    public ApplicationUser Owner { get; set; }
    public SubService SubService { get; set; }
    public CollaborationRequest CollaborationRequest { get; set; }
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<Report> Reports { get; set; } = new List<Report>();
    }
