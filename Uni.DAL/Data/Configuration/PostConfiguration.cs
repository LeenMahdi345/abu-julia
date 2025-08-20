using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Text.Json;
using Uni.DAL.Models;

namespace Uni.DAL.Data.Configuration
    {
    public class PostConfiguration : IEntityTypeConfiguration<Post>
        {
        public void Configure(EntityTypeBuilder<Post> builder)
            {

            builder.HasKey(p => p.Id);


            builder.Property(p => p.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()");

            // Converter: List<string> <-> JSON string
            var listToJson = new ValueConverter<List<string>, string>(
                        v => (v == null || v.Count == 0)
                                ? "[]"
                                : JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                        v => string.IsNullOrWhiteSpace(v)
                                ? new List<string>()
                                : (JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions)null) ?? new List<string>())
                    );

            var listComparer = new ValueComparer<List<string>>(
                (a, b) => (a ?? new List<string>()).SequenceEqual(b ?? new List<string>()),
                v => (v ?? new List<string>()).Aggregate(0, (acc, s) => HashCode.Combine(acc, s == null ? 0 : s.GetHashCode())),
                v => v == null ? new List<string>() : v.ToList()
            );


            builder.Property(p => p.Tags)
                .HasConversion(listToJson)
                .HasColumnType("nvarchar(max)")
                .IsRequired(false);

            builder.Property(p => p.Tags).Metadata.SetValueComparer(listComparer);

            builder.HasOne(p => p.User)
                   .WithMany(u => u.Posts)
                   .HasForeignKey(p => p.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(p => p.Comments)
                   .WithOne(c => c.Post)
                   .HasForeignKey(c => c.PostId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(p => p.Likes)
                   .WithOne(l => l.Post)
                   .HasForeignKey(l => l.PostId)
                   .OnDelete(DeleteBehavior.Cascade);
            }
        }
    }
