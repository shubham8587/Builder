using Builder.Domain.Platform.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Builder.Infrastructure.Platform.Forms.Configurations;

public class PlatformControlEventConfiguration : IEntityTypeConfiguration<PlatformControlEvent>
{
    public void Configure(EntityTypeBuilder<PlatformControlEvent> builder)
    {
        builder.ToTable("platform_control_event");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => new
        {
            x.PlatformControlId,
            x.EventTypeId,
            x.DisplayOrder
        });

        builder.Property(x => x.Expression)
               .HasMaxLength(2000);

        builder.Property(x => x.Script)
               .HasColumnType("text");

        builder.HasOne(x => x.PlatformControl)
               .WithMany(x => x.Events)
               .HasForeignKey(x => x.PlatformControlId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.EventType)
               .WithMany()
               .HasForeignKey(x => x.EventTypeId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ActionType)
               .WithMany()
               .HasForeignKey(x => x.ActionTypeId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}