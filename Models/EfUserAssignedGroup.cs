using System;
using System.Collections.Generic;

namespace AspNet10Simple.Models;

public partial class EfUserAssignedGroup
{
    public int EfUserAssignedGroupId { get; set; }

    public int EfUserId { get; set; }

    public int EfGroupId { get; set; }

    public virtual EfGroup EfGroup { get; set; } = null!;

    public virtual EfUser EfUser { get; set; } = null!;
}
