namespace Uni.DAL.Models;
public class SubService
    {
    public Guid Id { get; set; }
    public Guid ServiceId { get; set; }
    public string Name { get; set; }
    public Service Service { get; set; }
    public ICollection<Project> Projects { get; set; } = new List<Project>();
    }

