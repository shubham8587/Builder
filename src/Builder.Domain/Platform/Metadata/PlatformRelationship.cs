using Builder.Domain.Common;
using Builder.Domain.Platform.Registry;

namespace Builder.Domain.Platform.Metadata;

public class PlatformRelationship : BaseAuditEntity
{
    public Guid ParentTableId { get; set; }

    public Guid ParentColumnId { get; set; }

    public Guid ChildTableId { get; set; }

    public Guid ChildColumnId { get; set; }

    public Guid RelationshipTypeId { get; set; }

    public string? DisplayColumn { get; set; }

    public bool CascadeDelete { get; set; }

    public bool CascadeUpdate { get; set; }

    public PlatformTable? ParentTable { get; set; }

    public PlatformTable? ChildTable { get; set; }

    public PlatformColumn? ParentColumn { get; set; }

    public PlatformColumn? ChildColumn { get; set; }

    public PlatformMetadataValue? RelationshipType { get; set; }
}