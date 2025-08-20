using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Uni.DAL.Models;

namespace Uni.DAL.Data.Configuration
    {
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
        {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
            {

            builder.Property(u => u.AccountStatus)
                   .HasConversion<string>()
                    .HasDefaultValue(AccountStatus.Active);

            builder.Property(u => u.TotalPoints)
                   .HasDefaultValue(50);

            builder.Property(u => u.FrozenPoints)
                    .HasDefaultValue(0);


            builder.Property(u => u.Rank)
                   .HasConversion<string>()
                   .HasDefaultValue(UserRank.Beginner);
            }
        }
    }
