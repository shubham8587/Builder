using Builder.Domain.Common;
using Builder.Domain.Platform.Metadata;
using Builder.Domain.Platform.Registry;

namespace Builder.Domain.Platform.Forms;

public class PlatformControl : BaseAuditEntity
{
    // Parent
    public Guid PlatformSectionId { get; set; }

    public Guid? PlatformColumnId { get; set; }

    // Identification
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? DisplayName { get; set; }

    // Control Type
    public Guid ControlTypeId { get; set; }

    // Layout
    public int Row { get; set; }

    public int Column { get; set; }

    public int ColumnSpan { get; set; } = 1;

    public int RowSpan { get; set; } = 1;

    public int DisplayOrder { get; set; }

    // Appearance
    public string? Icon { get; set; }

    public string? CssClass { get; set; }

    public string? Style { get; set; }

    // Behaviour
    public bool IsVisible { get; set; } = true;

    public bool IsEnabled { get; set; } = true;

    public bool IsReadOnly { get; set; }

    // Navigation
    public PlatformSection? PlatformSection { get; set; }

    public PlatformColumn? PlatformColumn { get; set; }

    public PlatformMetadataValue? ControlType { get; set; }

    public ICollection<PlatformControlProperty> Properties { get; set; }
    = new List<PlatformControlProperty>();

    public ICollection<PlatformControlEvent> Events { get; set; }
    = new List<PlatformControlEvent>();

    public ICollection<PlatformDataProvider> DataProviders { get; set; }
    = new List<PlatformDataProvider>();
}