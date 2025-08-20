using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Uni.DAL.Models;
namespace Uni.DAL.Data.Configuration
    {
    public class UserSkillConfiguration : IEntityTypeConfiguration<UserSkill>
        {
        public void Configure(EntityTypeBuilder<UserSkill> builder)
            {

            builder.HasKey(us => new { us.UserId, us.SkillName });

            builder.Property(us => us.UserId)
                   .IsRequired();

            builder.Property(us => us.SkillName)
                    .IsRequired();

            builder.HasOne(us => us.User)
                   .WithMany(u => u.Skills)
                   .HasForeignKey(us => us.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            }
        }
    }
