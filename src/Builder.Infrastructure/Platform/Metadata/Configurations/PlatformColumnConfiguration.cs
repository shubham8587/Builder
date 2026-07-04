using Builder.Domain.Platform.Metadata;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Builder.Infrastructure.Platform.Metadata.Configurations;

public class PlatformColumnConfiguration : IEntityTypeConfiguration<PlatformColumn>
{
    public void Configure(EntityTypeBuilder<PlatformColumn> builder)
    {
        builder.ToTable("platform_column");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => new
        {
            x.PlatformTableId,
            x.PhysicalName
        }).IsUnique();

        builder.Property(x => x.PhysicalName)
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(x => x.DisplayName)
               .HasMaxLength(200)
               .IsRequired();

        builder.Property(x => x.Description)
               .HasMaxLength(1000);

        builder.Property(x => x.DefaultValue)
               .HasMaxLength(500);

        builder.HasOne(x => x.PlatformTable)
               .WithMany(x => x.Columns)
               .HasForeignKey(x => x.PlatformTableId);

        builder.HasOne(x => x.DatabaseType)
               .WithMany()
               .HasForeignKey(x => x.DatabaseTypeId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.BusinessType)
               .WithMany()
               .HasForeignKey(x => x.BusinessTypeId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ControlType)
               .WithMany()
               .HasForeignKey(x => x.ControlTypeId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}