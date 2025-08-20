namespace Uni.DAL.Models;
public enum messageStatus { Sended, Delivered, Readed }
public enum contentType { File, Text }
public class Message
    {
    public Guid Id { get; set; }
    public Guid ConversationId { get; set; }

    public contentType Content { get; set; }
    public messageStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime EditedAt { get; set; }
    public Conversation Conversation { get; set; }
    }

