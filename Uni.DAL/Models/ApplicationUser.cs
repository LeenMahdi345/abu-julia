using Microsoft.AspNetCore.Identity;
namespace Uni.DAL.Models;
public enum AccountStatus { Active, Disabled }
public enum UserRank { Beginner, Intermediate, Expert }
public class ApplicationUser : IdentityUser<Guid>
    {

    public string? ProfilePicture { get; set; }
    public string? Bio { get; set; }
    public string? UniversityMajor { get; set; }
    public string? AcademicYear { get; set; }
    public string? SocialLink { get; set; }
    public string UserName { get; set; }

    public AccountStatus AccountStatus { get; set; }
    public int TotalPoints { get; set; }
    public int FrozenPoints { get; set; }
    public int? AvailablePoints => TotalPoints - FrozenPoints;
    public UserRank? Rank { get; set; }
    public ICollection<Post> Posts { get; set; } = new List<Post>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<Like> Likes { get; set; } = new List<Like>();
    public ICollection<Project> Projects { get; set; } = new List<Project>();
    public ICollection<Review> ReviewsWritten { get; set; } = new List<Review>();
    public ICollection<CollaborationRequest> ClientCollabs { get; set; } = new List<CollaborationRequest>();
    public ICollection<CollaborationRequest> ProviderCollabs { get; set; } = new List<CollaborationRequest>();
    public ICollection<Report> ReportsFiled { get; set; } = new List<Report>();
    public ICollection<Report> ReportsAgainstMe { get; set; } = new List<Report>();
    public ICollection<Report> ReportsHandled { get; set; } = new List<Report>();
    public ICollection<Conversation> ConversationsAsSender { get; set; } = new List<Conversation>();
    public ICollection<Conversation> ConversationsAsReceiver { get; set; } = new List<Conversation>();
    public ICollection<UserSkill> Skills { get; set; } = new List<UserSkill>();
    public ICollection<Event> Events { get; set; } = new List<Event>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    }


