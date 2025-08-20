namespace Uni.DAL.Models;
public class Conversation
    {
    public Guid Id { get; set; }
    public Guid? SenderId { get; set; }
    public Guid? ReceiverId { get; set; }

    public ApplicationUser? Sender { get; set; }
    public ApplicationUser? Receiver { get; set; }
    public ICollection<Message> Messages { get; set; } = new List<Message>();
    }
