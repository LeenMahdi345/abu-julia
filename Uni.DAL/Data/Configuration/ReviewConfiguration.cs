using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Uni.DAL.Models;

namespace Uni.DAL.Data.Configuration
    {
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
        {
        public void Configure(EntityTypeBuilder<Review> builder)
            {

            builder.HasKey(r => r.Id);

            builder.ToTable(r =>
            {
                r.HasCheckConstraint("CK_Review_Rating", "[Rating] >= 1 AND [Rating] <= 5");
            });

            builder.Property(r => r.Rating).HasPrecision(2, 1);

            builder.Property(r => r.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()");

            builder.HasOne(r => r.Reviewer)
                   .WithMany(u => u.ReviewsWritten)
                   .HasForeignKey(r => r.ReviewerId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(r => r.Project)
                   .WithMany(p => p.Reviews)
                   .HasForeignKey(r => r.ProjectId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(r => r.CollaborationRequest)
                   .WithOne(c => c.Review)
                   .HasForeignKey<Review>(r => r.CollaborationRequestId)
                   .OnDelete(DeleteBehavior.Cascade);

            }
        }
    }
