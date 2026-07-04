using Builder.Domain.Common;
using Builder.Domain.Platform.Registry;

namespace Builder.Domain.Platform.Forms;

public class PlatformSection : BaseAuditEntity
{
    // Parent Form
    public Guid PlatformFormId { get; set; }

    // Parent Section (Supports Nested Sections)
    public Guid? ParentSectionId { get; set; }

    // Identification
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? DisplayName { get; set; }

    public string? Description { get; set; }

    // Layout
    public Guid LayoutTypeId { get; set; }

    public int ColumnCount { get; set; } = 2;

    public int DisplayOrder { get; set; }

    // Appearance
    public string? Icon { get; set; }

    public string? CssClass { get; set; }

    public string? Style { get; set; }

    // Behaviour
    public bool IsVisible { get; set; } = true;

    public bool IsCollapsible { get; set; }

    public bool IsCollapsed { get; set; }

    public bool ShowHeader { get; set; } = true;

    // Navigation
    public PlatformForm? PlatformForm { get; set; }

    public PlatformMetadataValue? LayoutType { get; set; }

    public PlatformSection? ParentSection { get; set; }

    public ICollection<PlatformSection> ChildSections { get; set; }
        = new List<PlatformSection>();

    public ICollection<PlatformControl> Controls { get; set; }
        = new List<PlatformControl>();
}