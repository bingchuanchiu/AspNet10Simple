using System;
using System.Collections.Generic;

namespace AspNet10Simple.Models;

public partial class EfGroupAssignedRole
{
    public int EfGroupAssignedRoleId { get; set; }

    public int EfGroupId { get; set; }

    public int EfRoleId { get; set; }

    public virtual EfGroup EfGroup { get; set; } = null!;

    public virtual EfRole EfRole { get; set; } = null!;
}
