using System;
using System.Collections.Generic;

namespace AspNet10Simple.Models;

public partial class EfRole
{
    public int EfRoleId { get; set; }

    public string? RoleName { get; set; }

    public string? DisplayName { get; set; }

    public string? Description { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual ICollection<EfGroupAssignedRole> EfGroupAssignedRoles { get; set; } = new List<EfGroupAssignedRole>();

    public virtual ICollection<EfRoleAssignedPermission> EfRoleAssignedPermissions { get; set; } = new List<EfRoleAssignedPermission>();

    public virtual ICollection<EfUserAssignedRole> EfUserAssignedRoles { get; set; } = new List<EfUserAssignedRole>();
}
