using Builder.Domain.Common;
using Builder.Domain.Platform.Registry;

namespace Builder.Domain.Platform.Metadata;

public class PlatformColumn : BaseAuditEntity
{
    // Parent Table
    public Guid PlatformTableId { get; set; }

    // Identification
    public string PhysicalName { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string? Description { get; set; }

    // Metadata References
    public Guid DatabaseTypeId { get; set; }

    public Guid? BusinessTypeId { get; set; }

    public Guid? ControlTypeId { get; set; }

    // Database
    public int? Length { get; set; }

    public int? Precision { get; set; }

    public int? Scale { get; set; }

    public string? DefaultValue { get; set; }

    // Behaviour
    public bool IsPrimaryKey { get; set; }

    public bool IsIdentity { get; set; }

    public bool IsNullable { get; set; }

    public bool IsUnique { get; set; }

    public bool IsIndexed { get; set; }

    // UI
    public bool IsVisible { get; set; } = true;

    public bool IsEditable { get; set; } = true;

    public bool IsSearchable { get; set; } = true;

    public bool IsSortable { get; set; } = true;

    public bool IsFilterable { get; set; } = true;

    public bool IsRequired { get; set; }

    public int DisplayOrder { get; set; }

    // Navigation
    public PlatformTable? PlatformTable { get; set; }

    public PlatformMetadataValue? DatabaseType { get; set; }

    public PlatformMetadataValue? BusinessType { get; set; }

    public PlatformMetadataValue? ControlType { get; set; }
}