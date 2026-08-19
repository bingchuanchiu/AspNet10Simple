using System;
using System.Collections.Generic;

namespace AspNet10Simple.Models;

public partial class EfGroupType
{
    public int EfGroupTypeId { get; set; }

    public string? GroupTypeName { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<EfGroup> EfGroups { get; set; } = new List<EfGroup>();
}
