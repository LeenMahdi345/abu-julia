
namespace Uni.DAL.Models;
public enum TaskStatus { ToDo, InProgress, InReview, Done }
public class ProjectTask
    {
    public Guid Id { get; set; }
    public Guid CollaborationRequestId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime Deadline { get; set; }
    public TaskStatus Status { get; set; }
    public int ProgressPercentage { get; set; }

    public CollaborationRequest CollaborationRequest { get; set; }
    }
