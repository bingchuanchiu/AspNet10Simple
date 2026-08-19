using System;
using System.Collections.Generic;

namespace AspNet10Simple.Models;

public partial class EfUserAssignedRole
{
    public int EfUserAssignedRoleId { get; set; }

    public int EfUserId { get; set; }

    public int EfRoleId { get; set; }

    public virtual EfRole EfRole { get; set; } = null!;

    public virtual EfUser EfUser { get; set; } = null!;
}
