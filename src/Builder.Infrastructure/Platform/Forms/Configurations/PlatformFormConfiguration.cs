using Builder.Domain.Platform.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Builder.Infrastructure.Platform.Forms.Configurations;

public class PlatformFormConfiguration : IEntityTypeConfiguration<PlatformForm>
{
    public void Configure(EntityTypeBuilder<PlatformForm> builder)
    {
        builder.ToTable("platform_form");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => new
        {
            x.PlatformTableId,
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

        builder.HasOne(x => x.PlatformTable)
               .WithMany()
               .HasForeignKey(x => x.PlatformTableId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}