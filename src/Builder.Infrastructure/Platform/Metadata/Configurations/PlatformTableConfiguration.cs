using Builder.Domain.Platform.Metadata;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Builder.Infrastructure.Platform.Metadata.Configurations;

public class PlatformTableConfiguration : IEntityTypeConfiguration<PlatformTable>
{
    public void Configure(EntityTypeBuilder<PlatformTable> builder)
    {
        builder.ToTable("platform_table");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.PhysicalName)
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(x => x.DisplayName)
               .HasMaxLength(200)
               .IsRequired();

        builder.Property(x => x.PluralName)
               .HasMaxLength(200)
               .IsRequired();

        builder.Property(x => x.SchemaName)
               .HasMaxLength(50)
               .IsRequired();

        builder.Property(x => x.Description)
               .HasMaxLength(1000);

        builder.Property(x => x.Icon)
               .HasMaxLength(100);

        builder.HasOne(x => x.PlatformModule)
               .WithMany(x => x.Tables)
               .HasForeignKey(x => x.PlatformModuleId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}