namespace Uni.DAL.Models;
public class UserSkill
    {
    public Guid UserId { get; set; }
    public string SkillName { get; set; }
    public ApplicationUser User { get; set; }
    }

