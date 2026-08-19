using System;
using System.Collections.Generic;

namespace AspNet10Simple.Models;

public partial class InvoiceStatusType
{
    public int InvoiceStatusTypeId { get; set; }

    public string? InvoiceStatusTypeName { get; set; }

    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}
