using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Uni.DAL.Models;

namespace Uni.DAL.Data.Configuration
    {
    public class ProjectTaskConfiguration : IEntityTypeConfiguration<ProjectTask>
        {
        public void Configure(EntityTypeBuilder<ProjectTask> builder)
            {

            builder.HasKey(t => t.Id);

            builder.Property(t => t.Status)
                   .HasConversion<string>()
                   .HasDefaultValue(Models.TaskStatus.ToDo);


            builder.HasOne(t => t.CollaborationRequest)
                   .WithMany(c => c.Tasks)
                   .HasForeignKey(t => t.CollaborationRequestId)
                   .OnDelete(DeleteBehavior.Cascade);
            }
        }
    }
