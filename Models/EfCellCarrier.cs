using System;
using System.Collections.Generic;

namespace AspNet10Simple.Models;

public partial class EfCellCarrier
{
    public int EfCellCarrierId { get; set; }

    public string CellCarrierName { get; set; } = null!;

    public string SmsGateway { get; set; } = null!;

    public bool? SmsNotifications { get; set; }

    public virtual ICollection<EfUserAssignedCellCarrier> EfUserAssignedCellCarriers { get; set; } = new List<EfUserAssignedCellCarrier>();
}
