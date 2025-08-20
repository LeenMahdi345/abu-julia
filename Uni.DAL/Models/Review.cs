namespace Uni.DAL.Models;
public class Review
    {
    public Guid Id { get; set; }
    public Guid ReviewerId { get; set; }
    public Guid ProjectId { get; set; }
    public Guid CollaborationRequestId { get; set; }

    public decimal Rating { get; set; }
    public string Content { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsClient { get; set; }

    public CollaborationRequest CollaborationRequest { get; set; }
    public ApplicationUser Reviewer { get; set; }
    public Project Project { get; set; }
    }


