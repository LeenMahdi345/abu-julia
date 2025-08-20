using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Uni.DAL.Models;

namespace Uni.DAL.Data.Configuration
    {
    public class EventConfiguration : IEntityTypeConfiguration<Event>
        {
        public void Configure(EntityTypeBuilder<Event> builder)
            {

            builder.HasKey(e => e.Id);


            builder.Property(e => e.Verb)
                   .HasConversion<string>();

            builder.Property(e => e.RefType)
                   .HasConversion<string>();

            builder.Property(e => e.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()");

            builder.HasOne(e => e.User)
                   .WithMany(u => u.Events)
                   .HasForeignKey(e => e.UserId)
                   .OnDelete(DeleteBehavior.Cascade);


            builder.HasMany(e => e.Notifications)
                    .WithOne(n => n.Events)
                    .HasForeignKey(n => n.EventId)
                    .OnDelete(DeleteBehavior.Cascade);



            }
        }
    }
