using Builder.Domain.Common;

namespace Builder.Domain.Platform.Registry;

public class PlatformMetadataValue : BaseAuditEntity
{
    public Guid PlatformMetadataCategoryId { get; set; }

    public Guid? ParentMetadataValueId { get; set; }

    // Identification
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? DisplayName { get; set; }

    public string? ShortDescription { get; set; }

    public string Description { get; set; } = string.Empty;

    // Value
    public string Value { get; set; } = string.Empty;

    // UI
    public string? Icon { get; set; }

    public string? Color { get; set; }

    public string? CssClass { get; set; }

    public string? GroupName { get; set; }

    // Search
    public string? Tags { get; set; }

    // Display
    public int DisplayOrder { get; set; }

    // Settings
    public string? JsonConfiguration { get; set; }

    // Flags
    public bool IsSystem { get; set; }

    public bool IsDefault { get; set; }

    public bool IsVisible { get; set; } = true;

    public bool IsEditable { get; set; } = true;

    // Navigation
    public PlatformMetadataCategory? PlatformMetadataCategory { get; set; }

    public PlatformMetadataValue? ParentMetadataValue { get; set; }

    public ICollection<PlatformMetadataValue> Children { get; set; }
        = new List<PlatformMetadataValue>();
}