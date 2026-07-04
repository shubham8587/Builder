using Builder.Domain.Common;
using Builder.Domain.Platform.Registry;

namespace Builder.Domain.Platform.Forms;

public class PlatformControlEvent : BaseAuditEntity
{
    // Parent Control
    public Guid PlatformControlId { get; set; }

    // Metadata
    public Guid EventTypeId { get; set; }

    public Guid? ActionTypeId { get; set; }

    // Configuration
    public string? Expression { get; set; }

    public string? Script { get; set; }

    public int DisplayOrder { get; set; }

    public bool StopProcessing { get; set; }

    // Navigation
    public PlatformControl? PlatformControl { get; set; }

    public PlatformMetadataValue? EventType { get; set; }

    public PlatformMetadataValue? ActionType { get; set; }
}