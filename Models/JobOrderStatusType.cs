using System;
using System.Collections.Generic;

namespace AspNet10Simple.Models;

public partial class JobOrderStatusType
{
    public int JobOrderStatusTypeId { get; set; }

    public string? JobOrderStatusTypeName { get; set; }

    public virtual ICollection<JobOrder> JobOrders { get; set; } = new List<JobOrder>();
}
