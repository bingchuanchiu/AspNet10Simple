using System;
using System.Collections.Generic;

namespace AspNet10Simple.Models;

public partial class EfGroupAssignedOu
{
    public int EfGroupAssignedOuId { get; set; }

    public int EfGroupId { get; set; }

    public int EfOuId { get; set; }

    public bool? Active { get; set; }
}
