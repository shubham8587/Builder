using Builder.Domain.Platform.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Builder.Infrastructure.Platform.Forms.Configurations;

public class PlatformSectionConfiguration : IEntityTypeConfiguration<PlatformSection>
{
    public void Configure(EntityTypeBuilder<PlatformSection> builder)
    {
        builder.ToTable("platform_section");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => new
        {
            x.PlatformFormId,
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

        builder.Property(x => x.Description)
               .HasMaxLength(2000);

        builder.Property(x => x.Icon)
               .HasMaxLength(200);

        builder.Property(x => x.CssClass)
               .HasMaxLength(200);

        builder.Property(x => x.Style)
               .HasMaxLength(1000);

        // Form
        builder.HasOne(x => x.PlatformForm)
               .WithMany(x => x.Sections)
               .HasForeignKey(x => x.PlatformFormId)
               .OnDelete(DeleteBehavior.Cascade);

        // Layout Type
        builder.HasOne(x => x.LayoutType)
               .WithMany()
               .HasForeignKey(x => x.LayoutTypeId)
               .OnDelete(DeleteBehavior.Restrict);

        // Parent Section
        builder.HasOne(x => x.ParentSection)
               .WithMany(x => x.ChildSections)
               .HasForeignKey(x => x.ParentSectionId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}