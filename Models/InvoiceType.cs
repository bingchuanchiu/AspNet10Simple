using System;
using System.Collections.Generic;

namespace AspNet10Simple.Models;

public partial class InvoiceType
{
    public int InvoiceTypeId { get; set; }

    public string? InvoiceTypeName { get; set; }

    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}
