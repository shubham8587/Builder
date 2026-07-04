using Builder.Domain.Platform.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Builder.Infrastructure.Platform.Application.Configurations;

public class PlatformMenuConfiguration : IEntityTypeConfiguration<PlatformMenu>
{
    public void Configure(EntityTypeBuilder<PlatformMenu> builder)
    {
        builder.ToTable("platform_menu");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
               .HasMaxLength(200)
               .IsRequired();

        builder.Property(x => x.Code)
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(x => x.Url)
               .HasMaxLength(500);

        builder.Property(x => x.Icon)
               .HasMaxLength(100);

        builder.HasOne(x => x.PlatformModule)
               .WithMany(x => x.Menus)
               .HasForeignKey(x => x.PlatformModuleId);

        builder.HasOne(x => x.ParentMenu)
               .WithMany(x => x.ChildMenus)
               .HasForeignKey(x => x.ParentMenuId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}