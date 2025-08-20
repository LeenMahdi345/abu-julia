namespace Uni.DAL.Models;
public enum ReportStatus { Pending, UnderReview, Dismissed, Resolved }
public class Report
    {
    public Guid Id { get; set; }
    public Guid ReporterId { get; set; }
    public Guid ReportedUserId { get; set; }
    public Guid? AdminId { get; set; }
    public Guid? ProjectId { get; set; }

    public string Reason { get; set; }
    public string Details { get; set; }
    public string? Img { get; set; }
    public ReportStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }


    public ApplicationUser Reporter { get; set; } = null!;
    public ApplicationUser ReportedUser { get; set; } = null!;
    public ApplicationUser Admin { get; set; }
    public Project? Project { get; set; }
    }

