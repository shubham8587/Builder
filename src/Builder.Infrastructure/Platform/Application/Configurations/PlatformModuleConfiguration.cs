using Builder.Domain.Platform.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Builder.Infrastructure.Platform.Application.Configurations;

public class PlatformModuleConfiguration : IEntityTypeConfiguration<PlatformModule>
{
    public void Configure(EntityTypeBuilder<PlatformModule> builder)
    {
        builder.ToTable("platform_module");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
               .HasMaxLength(200)
               .IsRequired();

        builder.Property(x => x.Code)
               .HasMaxLength(50)
               .IsRequired();

        builder.Property(x => x.Description)
               .HasMaxLength(500);

        builder.Property(x => x.Icon)
               .HasMaxLength(200);

        builder.HasOne(x => x.PlatformApplication)
               .WithMany(x => x.Modules)
               .HasForeignKey(x => x.PlatformApplicationId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}