using Builder.Domain.Common;

namespace Builder.Domain.Platform.Application;

public class PlatformMenu : BaseAuditEntity
{
    public Guid PlatformModuleId { get; set; }

    public Guid? ParentMenuId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;

    public string Icon { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }

    public bool IsVisible { get; set; } = true;

    public PlatformModule? PlatformModule { get; set; }

    public PlatformMenu? ParentMenu { get; set; }

    public ICollection<PlatformMenu> ChildMenus { get; set; }
        = new List<PlatformMenu>();
}