using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Text.Json;
using Uni.DAL.Models;

namespace Uni.DAL.Data.Configuration
    {
    public class ProjectConfiguration : IEntityTypeConfiguration<Project>
        {
        public void Configure(EntityTypeBuilder<Project> builder)
            {

            builder.HasKey(p => p.Id);


            builder.Property(p => p.Status)
                   .HasConversion<string>();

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
                .HasColumnType("nvarchar(max)");

            builder.Property(p => p.Tags).Metadata.SetValueComparer(listComparer);


            builder.HasOne(p => p.Owner)
                   .WithMany(u => u.Projects)
                   .HasForeignKey(p => p.OwnerId)
                   .OnDelete(DeleteBehavior.Restrict); //  اذا اليوزر انحذف او تعطل حسابه البروجيكت بضل

            builder.HasOne(p => p.SubService)
                   .WithMany(ss => ss.Projects)
                   .HasForeignKey(p => p.SubServiceId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(p => p.CollaborationRequest)
                   .WithOne(c => c.Project)
                   .HasForeignKey<Project>(p => p.CollaborationRequestId)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(p => p.Reviews)
                   .WithOne(r => r.Project)
                   .HasForeignKey(r => r.ProjectId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(p => p.Reports)
                   .WithOne(r => r.Project)
                   .HasForeignKey(r => r.ProjectId)
                   .OnDelete(DeleteBehavior.Cascade);
            }
        }
    }
