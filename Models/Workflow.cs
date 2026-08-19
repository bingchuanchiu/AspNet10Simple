using System;
using System.Collections.Generic;

namespace AspNet10Simple.Models;

public partial class Workflow
{
    public int WorkflowId { get; set; }

    public string? Name { get; set; }

    public string? Detail { get; set; }

    public int? ChangedBy { get; set; }

    public DateTime? ChangedAt { get; set; }

    public virtual ICollection<WorkItem> WorkItems { get; set; } = new List<WorkItem>();
}
