using System;
using System.Collections.Generic;

namespace AspNet10Simple.Models;

public partial class EfUserAssignedCellCarrier
{
    public int EfUserAssignedCellCarrierId { get; set; }

    public int EfUserId { get; set; }

    public int EfCellCarrierId { get; set; }

    public string Cellphone { get; set; } = null!;

    public bool? Active { get; set; }

    public virtual EfCellCarrier EfCellCarrier { get; set; } = null!;

    public virtual EfUser EfUser { get; set; } = null!;
}
