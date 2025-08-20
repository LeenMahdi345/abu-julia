using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Uni.DAL.Models;

namespace Uni.DAL.Data.Configuration
    {
    public class ReportConfiguration : IEntityTypeConfiguration<Report>
        {
        public void Configure(EntityTypeBuilder<Report> builder)
            {

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Status)
                   .HasConversion<string>()
                   .HasDefaultValue(ReportStatus.Pending);

            builder.Property(r => r.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()");

            builder.HasOne(r => r.Reporter)
                   .WithMany(u => u.ReportsFiled)
                   .HasForeignKey(r => r.ReporterId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.ReportedUser)
                   .WithMany(u => u.ReportsAgainstMe)
                   .HasForeignKey(r => r.ReportedUserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Project)
                   .WithMany(p => p.Reports)
                   .HasForeignKey(r => r.ProjectId)
                   .OnDelete(DeleteBehavior.SetNull);

            }
        }
    }
