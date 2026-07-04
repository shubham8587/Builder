using Builder.Domain.Platform.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Builder.Infrastructure.Platform.Application.Configurations;

public class PlatformApplicationConfiguration : IEntityTypeConfiguration<PlatformApplication>
{
    public void Configure(EntityTypeBuilder<PlatformApplication> builder)
    {
        builder.ToTable("platform_application");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
               .HasMaxLength(200)
               .IsRequired();

        builder.Property(x => x.Code)
               .HasMaxLength(50)
               .IsRequired();

        builder.Property(x => x.Description)
               .HasMaxLength(500);

        builder.Property(x => x.Version)
               .HasMaxLength(20);

        builder.Property(x => x.Logo)
               .HasMaxLength(500);

        builder.Property(x => x.Theme)
               .HasMaxLength(100);

    }
}