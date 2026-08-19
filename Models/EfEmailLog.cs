using System;
using System.Collections.Generic;

namespace AspNet10Simple.Models;

public partial class EfEmailLog
{
    public int EfEmailLogId { get; set; }

    public string? EmailFrom { get; set; }

    public string? EmailTo { get; set; }

    public string? EmailCc { get; set; }

    public string? EmailBcc { get; set; }

    public string? EmailSubject { get; set; }

    public string? EmailBody { get; set; }

    public byte[]? EmailAttachment { get; set; }

    public DateTime CreatedAt { get; set; }

    public int CreatedBy { get; set; }
}
