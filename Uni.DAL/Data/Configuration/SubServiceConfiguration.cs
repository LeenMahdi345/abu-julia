using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Uni.DAL.Models;

namespace Uni.DAL.Data.Configuration
    {
    public class SubServiceConfiguration : IEntityTypeConfiguration<SubService>
        {
        public void Configure(EntityTypeBuilder<SubService> builder)
            {
            builder.HasKey(ss => ss.Id);

            builder.HasOne(ss => ss.Service)
                   .WithMany(s => s.SubServices)
                   .HasForeignKey(ss => ss.ServiceId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(ss => ss.Projects)
                   .WithOne(p => p.SubService)
                   .HasForeignKey(p => p.SubServiceId)
                   .OnDelete(DeleteBehavior.Cascade);

            }
        }
    }
