using Builder.Domain.Common;
using Builder.Domain.Platform.Metadata;

namespace Builder.Domain.Platform.Application;

public class PlatformModule : BaseAuditEntity
{
    public Guid PlatformApplicationId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }

    public string? Icon { get; set; }

    public PlatformApplication? PlatformApplication { get; set; }

    public ICollection<PlatformMenu> Menus { get; set; }
    = new List<PlatformMenu>();

    public ICollection<PlatformTable> Tables { get; set; } = new List<PlatformTable>();
}