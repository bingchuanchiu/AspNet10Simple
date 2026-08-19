using System;
using System.Collections.Generic;

namespace AspNet10Simple.Models;

public partial class EfRoleAssignedPermission
{
    public int EfRoleAssignedPermissionId { get; set; }

    public int EfPermissionId { get; set; }

    public int EfRoleId { get; set; }

    public virtual EfPermission EfPermission { get; set; } = null!;

    public virtual EfRole EfRole { get; set; } = null!;
}
