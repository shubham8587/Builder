using Builder.Domain.Platform.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Builder.Infrastructure.Platform.Forms.Configurations;

public class PlatformControlConfiguration : IEntityTypeConfiguration<PlatformControl>
{
    public void Configure(EntityTypeBuilder<PlatformControl> builder)
    {
        builder.ToTable("platform_control");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => new
        {
            x.PlatformSectionId,
            x.Code
        }).IsUnique();

        builder.Property(x => x.Code)
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(x => x.Name)
               .HasMaxLength(200)
               .IsRequired();

        builder.Property(x => x.DisplayName)
               .HasMaxLength(200);

        builder.Property(x => x.Icon)
               .HasMaxLength(200);

        builder.Property(x => x.CssClass)
               .HasMaxLength(200);

        builder.Property(x => x.Style)
               .HasMaxLength(2000);

        builder.HasOne(x => x.PlatformSection)
               .WithMany(x => x.Controls)
               .HasForeignKey(x => x.PlatformSectionId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.PlatformColumn)
               .WithMany()
               .HasForeignKey(x => x.PlatformColumnId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ControlType)
               .WithMany()
               .HasForeignKey(x => x.ControlTypeId)
               .OnDelete(DeleteBehavior.Restrict);

    }
}