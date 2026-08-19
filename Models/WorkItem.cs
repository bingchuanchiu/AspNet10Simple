using System;
using System.Collections.Generic;

namespace AspNet10Simple.Models;

public partial class WorkItem
{
    public int WorkItemId { get; set; }

    public int WorkflowId { get; set; }

    public string? Name { get; set; }

    public int? CurrentItem { get; set; }

    public int? PreviousItem { get; set; }

    public int? ChangedBy { get; set; }

    public DateTime? ChangedAt { get; set; }

    public virtual Workflow Workflow { get; set; } = null!;
}
