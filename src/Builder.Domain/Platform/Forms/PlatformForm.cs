using Builder.Domain.Common;
using Builder.Domain.Platform.Metadata;

namespace Builder.Domain.Platform.Forms;

public class PlatformForm : BaseAuditEntity
{
    public Guid PlatformTableId { get; set; }

    // Identification
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? DisplayName { get; set; }

    public string? Description { get; set; }

    // UI
    public string? Icon { get; set; }

    public string? CssClass { get; set; }

    // Versioning
    public int Version { get; set; } = 1;

    // Flags
    public bool IsDefault { get; set; }

    public bool IsSystem { get; set; }

    public bool IsPublished { get; set; }

    // Navigation
    public PlatformTable? PlatformTable { get; set; }

    public ICollection<PlatformSection> Sections { get; set; }
    = new List<PlatformSection>();
}