using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Uni.DAL.Models;

namespace Uni.DAL.Data.Configuration
    {
    public class ServiceConfiguration : IEntityTypeConfiguration<Service>
        {
        public void Configure(EntityTypeBuilder<Service> builder)
            {
            builder.HasKey(s => s.Id);

            builder.HasMany(s => s.SubServices)
                   .WithOne(ss => ss.Service)
                   .HasForeignKey(ss => ss.ServiceId)
                   .OnDelete(DeleteBehavior.Cascade);
            }
        }
    }
