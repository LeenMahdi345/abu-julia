using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Uni.DAL.Models;

namespace Uni.DAL.Data.Configuration
    {
    public class NotificationsConfiguration : IEntityTypeConfiguration<Notification>
        {
        public void Configure(EntityTypeBuilder<Notification> builder)
            {

            builder.HasKey(n => n.Id);

            builder.Property(n => n.IsRead)
                   .HasDefaultValue(false);

            builder.Property(n => n.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()");

            builder.HasOne(n => n.ReceiverUser)
                   .WithMany(u => u.Notifications)
                   .HasForeignKey(n => n.ReceiverUserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(n => n.Events)
                   .WithMany(e => e.Notifications)
                   .HasForeignKey(n => n.EventId)
                   .OnDelete(DeleteBehavior.Cascade);

            }
        }
    }
