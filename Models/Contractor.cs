using System;
using System.Collections.Generic;

namespace AspNet10Simple.Models;

public partial class Contractor
{
    public int ContractorId { get; set; }

    public string? ContractorName { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? RemovedAt { get; set; }

    public int? RemovedBy { get; set; }
}
