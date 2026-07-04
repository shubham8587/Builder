using Builder.Domain.Platform.Registry;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Builder.Infrastructure.Platform.Registry.Configurations;

public class PlatformMetadataValueConfiguration : IEntityTypeConfiguration<PlatformMetadataValue>
{
    public void Configure(EntityTypeBuilder<PlatformMetadataValue> builder)
    {
        builder.ToTable("platform_metadata_value");

        builder.HasKey(x => x.Id);

        // Unique
        builder.HasIndex(x => new
        {
            x.PlatformMetadataCategoryId,
            x.Code
        }).IsUnique();

        // Basic Information
        builder.Property(x => x.Code)
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(x => x.Name)
               .HasMaxLength(200)
               .IsRequired();

        builder.Property(x => x.DisplayName)
               .HasMaxLength(200);

        builder.Property(x => x.ShortDescription)
               .HasMaxLength(500);

        builder.Property(x => x.Description)
               .HasMaxLength(2000);

        builder.Property(x => x.Value)
               .HasMaxLength(500)
               .IsRequired();

        // UI
        builder.Property(x => x.Icon)
               .HasMaxLength(200);

        builder.Property(x => x.Color)
               .HasMaxLength(50);

        builder.Property(x => x.CssClass)
               .HasMaxLength(200);

        builder.Property(x => x.GroupName)
               .HasMaxLength(100);

        builder.Property(x => x.Tags)
               .HasMaxLength(1000);

        // Configuration
        builder.Property(x => x.JsonConfiguration)
               .HasColumnType("jsonb");

        // Self Reference
        builder.HasOne(x => x.ParentMetadataValue)
               .WithMany(x => x.Children)
               .HasForeignKey(x => x.ParentMetadataValueId)
               .OnDelete(DeleteBehavior.Restrict);

        // Category
        builder.HasOne(x => x.PlatformMetadataCategory)
               .WithMany(x => x.Values)
               .HasForeignKey(x => x.PlatformMetadataCategoryId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}