using Builder.Domain.Common;
using Builder.Domain.Platform.Registry;

namespace Builder.Domain.Platform.Forms;

public class PlatformControlProperty : BaseAuditEntity
{
    // Parent Control
    public Guid PlatformControlId { get; set; }

    // Metadata Property
    public Guid PropertyTypeId { get; set; }

    // Value
    public string? Value { get; set; }

    // Ordering
    public int DisplayOrder { get; set; }

    // Flags
    public bool IsSystem { get; set; }

    // Navigation
    public PlatformControl? PlatformControl { get; set; }

    public PlatformMetadataValue? PropertyType { get; set; }
}