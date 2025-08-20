
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Uni.DAL.Models;


namespace Uni.DAL.Data.Configuration
    {
    public class CommentConfiguration : IEntityTypeConfiguration<Comment>
        {
        public void Configure(EntityTypeBuilder<Comment> builder)
            {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()");

            builder.HasOne(c => c.Post)
                   .WithMany(p => p.Comments)
                   .HasForeignKey(c => c.PostId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(c => c.User)
                   .WithMany(u => u.Comments)
                   .HasForeignKey(c => c.UserId)
                   .OnDelete(DeleteBehavior.Restrict);
            }
        }
    }
