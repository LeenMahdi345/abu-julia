namespace Uni.DAL.Models;
public class Service
    {
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Image { get; set; }
    public string Description { get; set; }
    public ICollection<SubService> SubServices { get; set; } = new List<SubService>();
    }

