using System;
using System.Collections.Generic;

namespace AspNet10Simple.Models;

public partial class EfPermission
{
    public int EfPermissionId { get; set; }

    public string? TableName { get; set; }

    public string PermissionName { get; set; } = null!;

    public string? DisplayName { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<EfRoleAssignedPermission> EfRoleAssignedPermissions { get; set; } = new List<EfRoleAssignedPermission>();
}
