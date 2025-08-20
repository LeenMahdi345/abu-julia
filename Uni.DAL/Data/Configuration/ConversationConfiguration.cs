using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Uni.DAL.Models;

namespace Uni.DAL.Data.Configuration
    {
    public class ConversationConfiguration : IEntityTypeConfiguration<Conversation>
        {
        public void Configure(EntityTypeBuilder<Conversation> builder)
            {

            builder.HasKey(c => c.Id);

            builder.HasOne(c => c.Sender)
                   .WithMany(u => u.ConversationsAsSender)
                   .HasForeignKey(c => c.SenderId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Receiver)
                .WithMany(u => u.ConversationsAsReceiver)
                .HasForeignKey(c => c.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(c => c.Messages)
                   .WithOne(m => m.Conversation)
                   .HasForeignKey(m => m.ConversationId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.ToTable(t => t.HasCheckConstraint("CK_Conversation_DistinctUsers", "[SenderId] <> [ReceiverId]"));


            builder.HasIndex(c => new { c.SenderId, c.ReceiverId })
                   .IsUnique()
                   .HasFilter("[SenderId] IS NOT NULL AND [ReceiverId] IS NOT NULL");
            }
        }
    }
