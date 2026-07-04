using Builder.Domain.Platform.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Builder.Infrastructure.Platform.Forms.Configurations;

public class PlatformControlPropertyConfiguration
    : IEntityTypeConfiguration<PlatformControlProperty>
{
    public void Configure(EntityTypeBuilder<PlatformControlProperty> builder)
    {
        builder.ToTable("platform_control_property");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => new
        {
            x.PlatformControlId,
            x.PropertyTypeId
        }).IsUnique();

        builder.Property(x => x.Value)
               .HasMaxLength(4000);

        builder.HasOne(x => x.PlatformControl)
               .WithMany(x => x.Properties)
               .HasForeignKey(x => x.PlatformControlId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.PropertyType)
               .WithMany()
               .HasForeignKey(x => x.PropertyTypeId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}