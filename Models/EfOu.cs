using System;
using System.Collections.Generic;

namespace AspNet10Simple.Models;

public partial class EfOu
{
    public int EfOuId { get; set; }

    public string? OuName { get; set; }

    public string? Type { get; set; }

    public string? Description { get; set; }
}
