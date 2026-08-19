using System;
using System.Collections.Generic;

namespace AspNet10Simple.Models;

public partial class EfExceptionLog
{
    public int EfExceptionLogId { get; set; }

    public string? Message { get; set; }

    public string? InnerException { get; set; }

    public string? StackTrace { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }
}
