namespace Uni.DAL.Models;
public class Notification
    {
    public Guid Id { get; set; }
    public Guid EventId { get; set; }
    public Guid ReceiverUserId { get; set; }

    public string Message { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }

    public ApplicationUser ReceiverUser { get; set; }
    public Event Events { get; set; }
    }

