using Builder.Domain.Platform.Application;
using Builder.Domain.Platform.Forms;
using Builder.Domain.Platform.Metadata;
using Builder.Domain.Platform.Registry;
using Builder.Domain.Security;
using Microsoft.EntityFrameworkCore;

namespace Builder.Infrastructure.Persistence;

public class BuilderDbContext : DbContext
{
    public BuilderDbContext(DbContextOptions<BuilderDbContext> options)
        : base(options)
    {
    }

    public DbSet<PlatformApplication> Applications => Set<PlatformApplication>();

    public DbSet<PlatformModule> PlatformModules => Set<PlatformModule>();

    public DbSet<PlatformMenu> PlatformMenus => Set<PlatformMenu>();

    public DbSet<PlatformRole> PlatformRoles => Set<PlatformRole>();

    public DbSet<PlatformTable> PlatformTables => Set<PlatformTable>();

    public DbSet<PlatformMetadataCategory> PlatformMetadataCategories
    => Set<PlatformMetadataCategory>();

    public DbSet<PlatformMetadataValue> PlatformMetadataValues
        => Set<PlatformMetadataValue>();

    public DbSet<PlatformColumn> PlatformColumns => Set<PlatformColumn>();

    public DbSet<PlatformRelationship> PlatformRelationships
    => Set<PlatformRelationship>();

    public DbSet<PlatformForm> PlatformForms
    => Set<PlatformForm>();

    public DbSet<PlatformSection> PlatformSections
    => Set<PlatformSection>();

    public DbSet<PlatformControl> PlatformControls
    => Set<PlatformControl>();

    public DbSet<PlatformControlProperty> PlatformControlProperties
    => Set<PlatformControlProperty>();

    public DbSet<PlatformControlEvent> PlatformControlEvents
    => Set<PlatformControlEvent>();

    public DbSet<PlatformDataProvider> PlatformDataProviders
    => Set<PlatformDataProvider>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("builder");

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BuilderDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}