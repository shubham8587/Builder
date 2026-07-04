using Builder.Domain.Common;
using Builder.Domain.Platform.Registry;

namespace Builder.Domain.Platform.Forms;

public class PlatformDataProvider : BaseAuditEntity
{
    // Parent Control
    public Guid PlatformControlId { get; set; }

    // Provider Type (Table, API, SQL, Function, etc.)
    public Guid ProviderTypeId { get; set; }

    // Configuration
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? ConnectionString { get; set; }

    public string? Source { get; set; }

    public string? Configuration { get; set; }

    public bool CacheEnabled { get; set; }

    public int? CacheDuration { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation
    public PlatformControl? PlatformControl { get; set; }

    public PlatformMetadataValue? ProviderType { get; set; }
}