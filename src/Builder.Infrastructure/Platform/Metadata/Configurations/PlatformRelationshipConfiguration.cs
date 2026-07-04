using Builder.Domain.Platform.Metadata;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Builder.Infrastructure.Platform.Metadata.Configurations;

public class PlatformRelationshipConfiguration
    : IEntityTypeConfiguration<PlatformRelationship>
{
    public void Configure(EntityTypeBuilder<PlatformRelationship> builder)
    {
        builder.ToTable("platform_relationship");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.DisplayColumn)
               .HasMaxLength(200);

        builder.HasOne(x => x.ParentTable)
               .WithMany()
               .HasForeignKey(x => x.ParentTableId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ChildTable)
               .WithMany()
               .HasForeignKey(x => x.ChildTableId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ParentColumn)
               .WithMany()
               .HasForeignKey(x => x.ParentColumnId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ChildColumn)
               .WithMany()
               .HasForeignKey(x => x.ChildColumnId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.RelationshipType)
               .WithMany()
               .HasForeignKey(x => x.RelationshipTypeId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}