using System;
using System.Collections.Generic;

namespace AspNet10Simple.Models;

public partial class EfConfirmatonCode
{
    public int EfConfirmationCodeId { get; set; }

    public int EfUserId { get; set; }

    public string Type { get; set; } = null!;

    public string? Code { get; set; }

    public string? Url { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual EfUser EfUser { get; set; } = null!;
}
