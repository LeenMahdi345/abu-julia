using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Uni.DAL.Models;
namespace Uni.DAL.Data.Configuration;
public class MessageConfiguration : IEntityTypeConfiguration<Message>
    {
    public void Configure(EntityTypeBuilder<Message> builder)
        {
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Status)
               .HasConversion<string>()
               .HasDefaultValue(messageStatus.Sended);

        builder.Property(m => m.Content)
               .HasConversion<string>()
               .HasDefaultValue(contentType.Text);

        builder.Property(m => m.CreatedAt)
               .HasDefaultValueSql("GETUTCDATE()");



        builder.HasOne(m => m.Conversation)
               .WithMany(c => c.Messages)
               .HasForeignKey(m => m.ConversationId)
               .OnDelete(DeleteBehavior.Cascade);
        }

    }
