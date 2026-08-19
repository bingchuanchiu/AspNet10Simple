using System;
using System.Collections.Generic;

namespace AspNet10Simple.Models;

public partial class EfDblog
{
    public int EfDbLogId { get; set; }

    public string? TableName { get; set; }

    public string? ColumnName { get; set; }

    public string? ColumnType { get; set; }

    public string? ColumnOldValue { get; set; }

    public string? ColumnNewValue { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }
}
