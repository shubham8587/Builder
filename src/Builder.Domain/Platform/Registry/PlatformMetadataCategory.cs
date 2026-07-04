using Builder.Domain.Common;

namespace Builder.Domain.Platform.Registry;

public class PlatformMetadataCategory : BaseAuditEntity
{
    // Identification
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? DisplayName { get; set; }

    public string Description { get; set; } = string.Empty;

    // UI
    public string? Icon { get; set; }

    public string? Color { get; set; }

    // Display
    public int DisplayOrder { get; set; }

    // Behavior
    public bool IsSystem { get; set; }

    public bool AllowHierarchy { get; set; }

    public bool AllowCustomValues { get; set; }

    // Navigation
    public ICollection<PlatformMetadataValue> Values { get; set; }
        = new List<PlatformMetadataValue>();
}