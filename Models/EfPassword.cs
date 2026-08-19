using System;
using System.Collections.Generic;

namespace AspNet10Simple.Models;

public partial class EfPassword
{
    public int EfPasswordId { get; set; }

    public int EfUserId { get; set; }

    public string PasswordSecret { get; set; } = null!;

    public bool? Disabled { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual EfUser EfUser { get; set; } = null!;
}
