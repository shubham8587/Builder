using Builder.Domain.Platform.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Builder.Infrastructure.Platform.Forms.Configurations;

public class PlatformDataProviderConfiguration : IEntityTypeConfiguration<PlatformDataProvider>
{
    public void Configure(EntityTypeBuilder<PlatformDataProvider> builder)
    {
        builder.ToTable("platform_data_provider");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
               .HasMaxLength(200)
               .IsRequired();

        builder.Property(x => x.Description)
               .HasMaxLength(1000);

        builder.Property(x => x.ConnectionString)
               .HasMaxLength(2000);

        builder.Property(x => x.Source)
               .HasColumnType("text");

        builder.Property(x => x.Configuration)
               .HasColumnType("jsonb");

        builder.HasOne(x => x.PlatformControl)
               .WithMany(x => x.DataProviders)
               .HasForeignKey(x => x.PlatformControlId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.ProviderType)
               .WithMany()
               .HasForeignKey(x => x.ProviderTypeId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}