using Builder.Domain.Platform.Registry;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Builder.Infrastructure.Platform.Registry.Configurations;

public class PlatformMetadataCategoryConfiguration : IEntityTypeConfiguration<PlatformMetadataCategory>
{
    public void Configure(EntityTypeBuilder<PlatformMetadataCategory> builder)
    {
        builder.ToTable("platform_metadata_category");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.Code)
               .IsUnique();

        builder.Property(x => x.Code)
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(x => x.Name)
               .HasMaxLength(200)
               .IsRequired();

        builder.Property(x => x.DisplayName)
               .HasMaxLength(200);

        builder.Property(x => x.Description)
               .HasMaxLength(2000);

        builder.Property(x => x.Icon)
               .HasMaxLength(200);

        builder.Property(x => x.Color)
               .HasMaxLength(50);

        builder.HasMany(x => x.Values)
               .WithOne(x => x.PlatformMetadataCategory)
               .HasForeignKey(x => x.PlatformMetadataCategoryId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}