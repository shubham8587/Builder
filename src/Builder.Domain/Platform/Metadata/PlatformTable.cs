using Builder.Domain.Common;
using Builder.Domain.Enums;
using Builder.Domain.Platform.Application;

namespace Builder.Domain.Platform.Metadata;

public class PlatformTable : BaseAuditEntity
{
    public Guid PlatformModuleId { get; set; }

    public string PhysicalName { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string PluralName { get; set; } = string.Empty;

    public string SchemaName { get; set; } = "public";

    public string Description { get; set; } = string.Empty;

    public string? Icon { get; set; }

    public PlatformEntityStatus Status { get; set; } = PlatformEntityStatus.Draft;

    public bool IsSystemTable { get; set; }

    public bool EnableAudit { get; set; } = true;

    public bool EnableSoftDelete { get; set; } = true;

    public bool EnableHistory { get; set; }

    public PlatformModule? PlatformModule { get; set; }

    public ICollection<PlatformColumn> Columns { get; set; } = new List<PlatformColumn>();
}