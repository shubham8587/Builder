using Builder.Domain.Common;

namespace Builder.Domain.Security;

public class PlatformRole : BaseAuditEntity
{
    public string Name { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public bool IsSystemRole { get; set; }
}