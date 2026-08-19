using System;
using System.Collections.Generic;

namespace AspNet10Simple.Models;

public partial class EfUserOu
{
    public int EfUserOuId { get; set; }

    public string? OuName { get; set; }

    public int EfUserId { get; set; }

    public DateTime? CreatedAt { get; set; }
}
