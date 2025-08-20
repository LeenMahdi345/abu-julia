using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Uni.DAL.Models;

namespace Uni.DAL.Data.Configuration
    {
    public class CollaborationRequestConfiguration : IEntityTypeConfiguration<CollaborationRequest>
        {
        public void Configure(EntityTypeBuilder<CollaborationRequest> builder)
            {

            builder.HasKey(c => c.Id);

            builder.Property(p => p.Status)
                   .HasConversion<string>();

            builder.ToTable(t => t.HasCheckConstraint(
                "CK_Collab_PointsOffered_NonNegative", "[PointsOffered] >= 0"));

            builder.Property(c => c.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()");

            builder.HasOne(c => c.Client)
                   .WithMany(u => u.ClientCollabs)
                   .HasForeignKey(c => c.ClientId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Provider)
                   .WithMany(u => u.ProviderCollabs)
                   .HasForeignKey(c => c.ProviderId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Project)
                   .WithOne(p => p.CollaborationRequest)
                   .HasForeignKey<Project>(p => p.CollaborationRequestId)
                   .OnDelete(DeleteBehavior.SetNull);
            }
        }
    }
